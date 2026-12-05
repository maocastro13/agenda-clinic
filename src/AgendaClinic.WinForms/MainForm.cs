using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgendaClinic.Contracts;
using AgendaClinic.WinForms.Presentation;
using AgendaClinic.WinForms.Services;

namespace AgendaClinic.WinForms
{
    /// <summary>Main window: daily agenda per clinic and doctor. It only orchestrates; HTTP lives in <see cref="ApiClient"/>.</summary>
    public partial class MainForm : Form
    {
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private readonly List<DoctorDto> _doctors = new List<DoctorDto>();
        private List<ProcedureDto> _procedures = new List<ProcedureDto>();
        private ClientSettings _settings;
        private ApiClient _api;
        private ClinicDto _currentClinic;
        private Font _busyFont;
        private Font _itemFont;
        private bool _suppressEvents;
        private bool _refreshing;
        private bool _refreshPending;
        private int _busyCount;
        private AgendaRealtimeClient _realtime;
        private bool _reconnectingHub;

        /// <summary>Creates the main form.</summary>
        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>Doctor currently selected, or null.</summary>
        private DoctorDto SelectedDoctor
        {
            get { return doctorCombo.SelectedItem as DoctorDto; }
        }

        /// <summary>Item currently selected in the agenda list, or null.</summary>
        private AgendaItem SelectedItem
        {
            get { return agendaList.SelectedItem as AgendaItem; }
        }

        /// <summary>Reloads the agenda of the selected day and doctor. Also used by polling and, later, by SignalR.</summary>
        public async Task RefreshAgendaAsync()
        {
            if (_api == null || _currentClinic == null)
            {
                return;
            }

            if (_refreshing)
            {
                _refreshPending = true;
                return;
            }

            _refreshing = true;
            try
            {
                do
                {
                    _refreshPending = false;
                    await LoadAgendaOnceAsync().ConfigureAwait(true);
                }
                while (_refreshPending);
            }
            catch (ApiException ex)
            {
                SetStatus(ex.Message, true);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                _refreshing = false;
            }
        }

        private async Task LoadAgendaOnceAsync()
        {
            DoctorDto doctor = SelectedDoctor;
            DateTime date = monthCalendar.SelectionStart.Date;
            bool includeBusy = showBusyCheck.Checked;
            dateLabel.Text = AgendaFormatter.FormatLongDate(date);
            if (doctor == null)
            {
                agendaList.Items.Clear();
                UpdateButtons();
                return;
            }

            AgendaDto agenda = await _api.GetAgendaAsync(date, doctor.Id, includeBusy, _lifetime.Token).ConfigureAwait(true);
            if (SelectedDoctor != doctor || monthCalendar.SelectionStart.Date != date || showBusyCheck.Checked != includeBusy)
            {
                _refreshPending = true;
                return;
            }

            BindAgenda(agenda);
            await RefreshBoldedDatesAsync(doctor).ConfigureAwait(true);
            await RefreshPendingReplicationCountAsync().ConfigureAwait(true);
            SetStatus("Conectado a " + _api.BaseUrl + " como " + _currentClinic.Name, false);
        }

        private void BindAgenda(AgendaDto agenda)
        {
            int selectedId = SelectedItem != null && !SelectedItem.IsBusy ? SelectedItem.Appointment.Id : -1;
            var items = new List<AgendaItem>();
            foreach (AppointmentDto appointment in agenda.Appointments)
            {
                if (appointment.Status != AppointmentStatus.Cancelled)
                {
                    items.Add(AgendaItem.FromAppointment(appointment));
                }
            }

            foreach (BusyBlockDto block in agenda.BusyBlocks)
            {
                items.Add(AgendaItem.FromBusy(block));
            }

            items.Sort((a, b) => a.Start.CompareTo(b.Start));

            agendaList.BeginUpdate();
            agendaList.Items.Clear();
            foreach (AgendaItem item in items)
            {
                int index = agendaList.Items.Add(item);
                if (!item.IsBusy && item.Appointment.Id == selectedId)
                {
                    agendaList.SelectedIndex = index;
                }
            }

            agendaList.EndUpdate();
            UpdateButtons();
        }

        private async Task RefreshBoldedDatesAsync(DoctorDto doctor)
        {
            SelectionRange range = monthCalendar.GetDisplayRange(false);
            var dates = new List<DateTime>();
            DateTime month = new DateTime(range.Start.Year, range.Start.Month, 1);
            while (month <= range.End)
            {
                List<DateTime> days = await _api.GetDaysWithAppointmentsAsync(month.Year, month.Month, doctor.Id, _lifetime.Token).ConfigureAwait(true);
                dates.AddRange(days);
                month = month.AddMonths(1);
            }

            monthCalendar.BoldedDates = dates.ToArray();
        }

        private async Task RefreshPendingReplicationCountAsync()
        {
            List<ReplicationTaskDto> pending = await _api.GetReplicationTasksAsync(true, _lifetime.Token).ConfigureAwait(true);
            replicationButton.Text = pending.Count == 0 ? "Cola de replicación" : "Cola de replicación (" + pending.Count + ")";
        }

        /// <summary>Creates a new hub connection for the current clinic key and starts it; never throws.</summary>
        private async Task RestartRealtimeAsync(string clinicKey)
        {
            DisposeRealtime();
            var client = new AgendaRealtimeClient(_api.BaseUrl, clinicKey);
            client.AgendaChanged += Realtime_AgendaChanged;
            client.ConnectionStateChanged += Realtime_ConnectionStateChanged;
            _realtime = client;
            ApplyRealtimeState(RealtimeState.Disconnected);
            DoctorDto doctor = SelectedDoctor;
            if (doctor != null)
            {
                await client.SubscribeDoctorAsync(doctor.Id).ConfigureAwait(true);
            }

            bool connected = await client.StartAsync().ConfigureAwait(true);
            if (!connected && _realtime == client)
            {
                ApplyRealtimeState(RealtimeState.Disconnected);
            }
        }

        private void DisposeRealtime()
        {
            if (_realtime != null)
            {
                _realtime.Dispose();
                _realtime = null;
            }
        }

        private void Realtime_ConnectionStateChanged(object sender, RealtimeState state)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action<RealtimeState>(ApplyRealtimeState), state);
            }
        }

        private void Realtime_AgendaChanged(object sender, AgendaChangedEvent change)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action<AgendaChangedEvent>(HandleAgendaChanged), change);
            }
        }

        /// <summary>Shows the hub state and runs the polling fallback only while the hub is not connected.</summary>
        private void ApplyRealtimeState(RealtimeState state)
        {
            switch (state)
            {
                case RealtimeState.Connected:
                    pollingTimer.Enabled = false;
                    realtimeLabel.Text = "Tiempo real: conectado";
                    realtimeLabel.ForeColor = Color.FromArgb(30, 110, 60);
                    break;
                case RealtimeState.Reconnecting:
                    pollingTimer.Enabled = true;
                    realtimeLabel.Text = "Tiempo real: reconectando – actualizando cada " + _settings.PollingSeconds + " s";
                    realtimeLabel.ForeColor = Color.DarkOrange;
                    break;
                default:
                    pollingTimer.Enabled = true;
                    realtimeLabel.Text = "Tiempo real no disponible – actualizando cada " + _settings.PollingSeconds + " s";
                    realtimeLabel.ForeColor = ColorHelper.ErrorRed;
                    break;
            }
        }

        private async void HandleAgendaChanged(AgendaChangedEvent change)
        {
            DoctorDto doctor = SelectedDoctor;
            if (doctor == null || change.DoctorId != doctor.Id || _currentClinic == null)
            {
                return;
            }

            try
            {
                DateTime day = monthCalendar.SelectionStart.Date;
                bool affectsDay = change.Start.Date == day || (change.PreviousStart.HasValue && change.PreviousStart.Value.Date == day);
                if (affectsDay)
                {
                    await RefreshAgendaAsync();
                }
                else
                {
                    await RefreshBoldedDatesAsync(doctor);
                }

                string action;
                switch (change.Kind)
                {
                    case AgendaChangeKind.Created:
                        action = "creada";
                        break;
                    case AgendaChangeKind.Updated:
                        action = "movida";
                        break;
                    default:
                        action = "cancelada";
                        break;
                }

                string where = change.ClinicId == _currentClinic.Id ? "en esta sede" : "en otra sede";
                SetStatus("Actualizado en tiempo real: cita " + action + " " + where + " " + change.Start.ToString("HH:mm", AgendaFormatter.Culture), false);
            }
            catch (ApiException ex)
            {
                SetStatus(ex.Message, true);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async Task ReloadAllAsync()
        {
            var entry = clinicCombo.SelectedItem as ClientSettings.ClinicEntry;
            if (entry == null)
            {
                return;
            }

            SetBusy(true);
            try
            {
                _api.SetClinicKey(entry.Key);
                _currentClinic = null;
                List<ClinicDto> clinics = await _api.GetClinicsAsync(_lifetime.Token).ConfigureAwait(true);
                foreach (ClinicDto clinic in clinics)
                {
                    if (clinic.IsCurrent)
                    {
                        _currentClinic = clinic;
                    }
                }

                if (_currentClinic == null)
                {
                    throw new ApiException(0, "La API no identificó la sede para la clave configurada.");
                }

                _procedures = await _api.GetProceduresAsync(_lifetime.Token).ConfigureAwait(true);
                List<DoctorDto> doctors = await _api.GetDoctorsAsync(_currentClinic.Id, _lifetime.Token).ConfigureAwait(true);
                ApplyClinicBranding();
                FillDoctors(doctors);
                await RefreshAgendaAsync().ConfigureAwait(true);
                await RestartRealtimeAsync(entry.Key).ConfigureAwait(true);
            }
            catch (ApiException ex)
            {
                _currentClinic = null;
                DisposeRealtime();
                ApplyRealtimeState(RealtimeState.Disconnected);
                agendaList.Items.Clear();
                SetStatus(ex.Message, true);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ApplyClinicBranding()
        {
            Color color = ColorHelper.FromHex(_currentClinic.Color);
            Image old = logoBox.Image;
            logoBox.Image = LogoFactory.Create("AC", color, 96);
            if (old != null)
            {
                old.Dispose();
            }

            Text = "AgendaClinic – " + _currentClinic.Name;
        }

        private void FillDoctors(List<DoctorDto> doctors)
        {
            int previousId = SelectedDoctor != null ? SelectedDoctor.Id : -1;
            _suppressEvents = true;
            try
            {
                _doctors.Clear();
                _doctors.AddRange(doctors);
                doctorCombo.DisplayMember = "FullName";
                doctorCombo.Items.Clear();
                int selectedIndex = 0;
                for (int i = 0; i < _doctors.Count; i++)
                {
                    doctorCombo.Items.Add(_doctors[i]);
                    if (_doctors[i].Id == previousId)
                    {
                        selectedIndex = i;
                    }
                }

                if (doctorCombo.Items.Count > 0)
                {
                    doctorCombo.SelectedIndex = selectedIndex;
                }
            }
            finally
            {
                _suppressEvents = false;
            }

            ShowDoctorInfo();
        }

        private void ShowDoctorInfo()
        {
            DoctorDto doctor = SelectedDoctor;
            Image old = doctorPhoto.Image;
            if (doctor == null)
            {
                doctorPhoto.Image = null;
                specialtyLabel.Text = string.Empty;
                workingDaysLabel.Text = string.Empty;
            }
            else
            {
                doctorPhoto.Image = AvatarFactory.Create(doctor.FullName, 144);
                specialtyLabel.Text = doctor.Specialty;
                workingDaysLabel.Text = "Atiende: " + AgendaFormatter.FormatWorkingDays(doctor.WorkingDaysAtCurrentClinic);
            }

            if (old != null)
            {
                old.Dispose();
            }
        }

        private void SetStatus(string text, bool isError)
        {
            statusLabel.Text = text;
            statusLabel.ForeColor = isError ? ColorHelper.ErrorRed : Color.FromArgb(30, 110, 60);
        }

        private void SetBusy(bool busy)
        {
            _busyCount += busy ? 1 : -1;
            bool isBusy = _busyCount > 0;
            Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;
            clinicCombo.Enabled = !isBusy;
            doctorCombo.Enabled = !isBusy;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool idle = _busyCount == 0;
            AgendaItem item = SelectedItem;
            bool hasOwn = item != null && !item.IsBusy;
            newButton.Enabled = idle && SelectedDoctor != null;
            newButton.BackColor = newButton.Enabled ? Color.FromArgb(30, 90, 168) : Color.Gainsboro;
            editButton.Enabled = idle && hasOwn;
            cancelAppointmentButton.Enabled = idle && hasOwn;
            refreshButton.Enabled = idle;
        }

        private bool EnsureOwnAppointment(out AppointmentDto appointment)
        {
            AgendaItem item = SelectedItem;
            appointment = null;
            if (item == null)
            {
                MessageBox.Show(this, "Seleccione una cita de la lista.", "Agenda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (item.IsBusy)
            {
                MessageBox.Show(this, "Este bloque pertenece a otra sede o a una agenda externa y no se puede modificar desde aquí.", "Bloque ocupado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            appointment = item.Appointment;
            return true;
        }

        private async Task OpenAppointmentFormAsync(AppointmentDto editing)
        {
            DoctorDto doctor = SelectedDoctor;
            if (doctor == null || _currentClinic == null)
            {
                return;
            }

            DateTime initial = monthCalendar.SelectionStart.Date;
            using (var form = new AppointmentForm(_api, doctor, _currentClinic, _procedures, initial, editing))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    if (form.SavedStart.HasValue)
                    {
                        monthCalendar.SetDate(form.SavedStart.Value.Date);
                    }

                    await RefreshAgendaAsync().ConfigureAwait(true);
                }
            }
        }

        /// <summary>
        /// When the client could not load because a local API is not running, waits a moment (it may be starting
        /// together with the client) and then offers to start it.
        /// </summary>
        private async Task OfferToStartLocalApiAsync()
        {
            string baseUrl = _api.BaseUrl;
            string project = LocalApiLauncher.FindProject(baseUrl);
            if (_currentClinic != null || project == null)
            {
                return;
            }

            pollingTimer.Enabled = false;
            try
            {
                SetStatus("Esperando a la API…", false);
                if (!await LocalApiLauncher.WaitUntilReachableAsync(baseUrl, TimeSpan.FromSeconds(8), _lifetime.Token))
                {
                    DialogResult answer = MessageBox.Show(this, "La API de AgendaClinic no está en ejecución.\n\n¿Desea iniciarla ahora?",
                        "Iniciar la API", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (answer != DialogResult.Yes)
                    {
                        SetStatus("La API no está en ejecución. Iníciela y pulse Actualizar.", true);
                        return;
                    }

                    LocalApiLauncher.Start(project, baseUrl);
                    SetStatus("Iniciando la API… la primera vez puede tardar un par de minutos.", false);
                    if (!await LocalApiLauncher.WaitUntilReachableAsync(baseUrl, TimeSpan.FromMinutes(3), _lifetime.Token))
                    {
                        SetStatus("La API no respondió. Revise la ventana \"AgendaClinic API\" para ver el error.", true);
                        return;
                    }
                }

                await ReloadAllAsync();
            }
            finally
            {
                pollingTimer.Enabled = !_lifetime.IsCancellationRequested && (_realtime == null || _realtime.State != RealtimeState.Connected);
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            string error;
            if (!ClientSettings.TryLoad(out _settings, out error))
            {
                MessageBox.Show(this, error, "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            _api = new ApiClient(_settings.Api.BaseUrl, _settings.Api.TimeoutSeconds);
            _busyFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            _itemFont = new Font("Segoe UI", 9.5F);
            monthCalendar.SetDate(DateTime.Today);
            dateLabel.Text = AgendaFormatter.FormatLongDate(DateTime.Today);
            toolTip.SetToolTip(icsLink, "Copia la dirección del feed .ics con las horas ocupadas del médico.");

            _suppressEvents = true;
            foreach (ClientSettings.ClinicEntry clinic in _settings.Clinics)
            {
                clinicCombo.Items.Add(clinic);
            }

            clinicCombo.SelectedIndex = 0;
            _suppressEvents = false;

            pollingTimer.Interval = _settings.PollingSeconds * 1000;
            pollingTimer.Enabled = true;
            UpdateButtons();
            try
            {
                await ReloadAllAsync();
                await OfferToStartLocalApiAsync();
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            pollingTimer.Enabled = false;
            DisposeRealtime();
            _lifetime.Cancel();
            if (_api != null)
            {
                _api.Dispose();
            }

            if (_busyFont != null)
            {
                _busyFont.Dispose();
                _itemFont.Dispose();
            }
        }

        private async void clinicCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || _api == null)
            {
                return;
            }

            await ReloadAllAsync();
        }

        private async void doctorCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents)
            {
                return;
            }

            ShowDoctorInfo();
            if (_realtime != null && SelectedDoctor != null)
            {
                await _realtime.SubscribeDoctorAsync(SelectedDoctor.Id);
            }

            await RefreshAgendaAsync();
        }

        private async void monthCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            await RefreshAgendaAsync();
        }

        private async void showBusyCheck_CheckedChanged(object sender, EventArgs e)
        {
            await RefreshAgendaAsync();
        }

        private async void pollingTimer_Tick(object sender, EventArgs e)
        {
            if (_currentClinic == null)
            {
                await ReloadAllAsync();
                return;
            }

            await RefreshAgendaAsync();
            await TryReconnectRealtimeAsync();
        }

        private async Task TryReconnectRealtimeAsync()
        {
            AgendaRealtimeClient client = _realtime;
            if (client == null || _reconnectingHub || client.State != RealtimeState.Disconnected)
            {
                return;
            }

            _reconnectingHub = true;
            try
            {
                await client.StartAsync();
            }
            finally
            {
                _reconnectingHub = false;
            }
        }

        private async void replicationButton_Click(object sender, EventArgs e)
        {
            using (var form = new ReplicationForm(_api))
            {
                form.ShowDialog(this);
            }

            try
            {
                await RefreshPendingReplicationCountAsync();
            }
            catch (ApiException ex)
            {
                SetStatus(ex.Message, true);
            }
        }

        private async void importButton_Click(object sender, EventArgs e)
        {
            DoctorDto doctor = SelectedDoctor;
            if (doctor == null)
            {
                return;
            }

            using (var form = new ImportIcsForm(_api, doctor))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await RefreshAgendaAsync();
                }
            }
        }

        private async void refreshButton_Click(object sender, EventArgs e)
        {
            SetBusy(true);
            try
            {
                await RefreshAgendaAsync();
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void agendaList_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private async void agendaList_DoubleClick(object sender, EventArgs e)
        {
            AppointmentDto appointment;
            if (EnsureOwnAppointment(out appointment))
            {
                await OpenAppointmentFormAsync(appointment);
            }
        }

        private async void newButton_Click(object sender, EventArgs e)
        {
            await OpenAppointmentFormAsync(null);
        }

        private async void editButton_Click(object sender, EventArgs e)
        {
            AppointmentDto appointment;
            if (EnsureOwnAppointment(out appointment))
            {
                await OpenAppointmentFormAsync(appointment);
            }
        }

        private async void cancelAppointmentButton_Click(object sender, EventArgs e)
        {
            AppointmentDto appointment;
            if (!EnsureOwnAppointment(out appointment))
            {
                return;
            }

            string details = "Paciente: " + appointment.PatientName + "\n"
                + "Procedimiento: " + appointment.ProcedureName + "\n"
                + "Fecha: " + AgendaFormatter.FormatLongDate(appointment.Start) + "\n"
                + "Hora: " + AgendaFormatter.FormatTimeRange(appointment.Start, appointment.End);
            DialogResult answer = MessageBox.Show(this, "¿Desea cancelar esta cita?\n\n" + details, "Cancelar cita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await _api.CancelAppointmentAsync(appointment.Id, _lifetime.Token);
                await RefreshAgendaAsync();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo cancelar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void icsLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DoctorDto doctor = SelectedDoctor;
            if (doctor == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(doctor.BusyFeedPath))
            {
                MessageBox.Show(this, "Este médico no trabaja en esta sede; solo su sede puede compartir el enlace.", "Enlace .ics", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string url = _api.BaseUrl + doctor.BusyFeedPath.TrimStart('/');
            try
            {
                Clipboard.SetText(url);
                SetStatus("Enlace copiado al portapapeles", false);
                toolTip.Show("Enlace copiado al portapapeles", icsLink, 0, icsLink.Height + 4, 2500);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "No se pudo acceder al portapapeles. Enlace:\n" + url, "Enlace .ics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void readmeLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(_settings.ReadmeUrl) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo abrir el manual:\n" + ex.Message, "Manual", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void agendaList_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            var item = (AgendaItem)agendaList.Items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Color back = selected ? ColorHelper.LightBlue : (item.IsBusy ? ColorHelper.BusyBackground : Color.White);
            using (var backBrush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            Rectangle textBounds = e.Bounds;
            textBounds.X += 16;
            textBounds.Width -= 20;
            Color textColor = Color.Black;
            Font font = _itemFont ?? e.Font;
            if (item.IsBusy)
            {
                textColor = Color.DimGray;
                font = _busyFont ?? e.Font;
                var bar = new Rectangle(e.Bounds.X, e.Bounds.Y + 2, 8, e.Bounds.Height - 4);
                if (item.Busy.Kind == BusyBlockKind.External)
                {
                    using (var hatch = new System.Drawing.Drawing2D.HatchBrush(System.Drawing.Drawing2D.HatchStyle.WideUpwardDiagonal, ColorHelper.BusyGray, ColorHelper.BusyBackground))
                    {
                        e.Graphics.FillRectangle(hatch, bar);
                    }
                }
                else
                {
                    using (var solid = new SolidBrush(ColorHelper.BusyGray))
                    {
                        e.Graphics.FillRectangle(solid, bar);
                    }
                }
            }
            else
            {
                using (var barBrush = new SolidBrush(item.Color))
                {
                    e.Graphics.FillRectangle(barBrush, e.Bounds.X, e.Bounds.Y + 2, 8, e.Bounds.Height - 4);
                }
            }

            TextRenderer.DrawText(e.Graphics, item.ToString(), font, textBounds, textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            e.Graphics.DrawLine(Pens.Gainsboro, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }
    }
}
