using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgendaClinic.Contracts;
using AgendaClinic.WinForms.Presentation;
using AgendaClinic.WinForms.Services;

namespace AgendaClinic.WinForms
{
    /// <summary>Dialog to book a new appointment or to move / edit an existing one.</summary>
    public partial class AppointmentForm : Form
    {
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private readonly ApiClient _api;
        private readonly DoctorDto _doctor;
        private readonly ClinicDto _clinic;
        private readonly AppointmentDto _editing;
        private DateTime? _suggestedStart;
        private bool _loadingInputs;

        /// <summary>Creates the form for the designer.</summary>
        public AppointmentForm()
        {
            InitializeComponent();
        }

        /// <summary>Creates the form in create mode (<paramref name="editing"/> null) or edit mode.</summary>
        /// <param name="api">API client.</param>
        /// <param name="doctor">Doctor of the agenda.</param>
        /// <param name="clinic">Calling clinic.</param>
        /// <param name="procedures">Available procedures.</param>
        /// <param name="initialDate">Day proposed for a new appointment.</param>
        /// <param name="editing">Appointment to edit, or null to create one.</param>
        public AppointmentForm(ApiClient api, DoctorDto doctor, ClinicDto clinic, IList<ProcedureDto> procedures, DateTime initialDate, AppointmentDto editing)
            : this()
        {
            _api = api;
            _doctor = doctor;
            _clinic = clinic;
            _editing = editing;
            _loadingInputs = true;

            doctorLabel.Text = "Médico: " + doctor.FullName + " · " + clinic.Name;
            foreach (ProcedureDto procedure in procedures)
            {
                procedureCombo.Items.Add(procedure);
            }

            foreach (string service in ServiceCatalog.AdditionalServices)
            {
                servicesList.Items.Add(service);
            }

            if (editing == null)
            {
                datePicker.Value = initialDate.Date < DateTime.Today ? DateTime.Today : initialDate.Date;
                timePicker.Value = DateTime.Today.AddHours(9);
            }
            else
            {
                LoadForEditing(editing, procedures);
            }

            _loadingInputs = false;
            UpdateEndLabel();
        }

        /// <summary>Start of the appointment that was saved (valid when the result is OK).</summary>
        public DateTime? SavedStart { get; private set; }

        private ProcedureDto SelectedProcedure
        {
            get { return procedureCombo.SelectedItem as ProcedureDto; }
        }

        private DateTime SelectedStart
        {
            get { return datePicker.Value.Date + new TimeSpan(timePicker.Value.Hour, timePicker.Value.Minute, 0); }
        }

        private void LoadForEditing(AppointmentDto appointment, IList<ProcedureDto> procedures)
        {
            Text = "Mover / editar cita";
            titleLabel.Text = "Mover / editar cita";
            var patient = new PatientDto { Id = appointment.PatientId, FullName = appointment.PatientName };
            patientCombo.Items.Add(patient);
            patientCombo.SelectedIndex = 0;
            patientSearchBox.Enabled = false;
            searchButton.Enabled = false;
            newPatientButton.Enabled = false;
            patientCombo.Enabled = false;

            for (int i = 0; i < procedures.Count; i++)
            {
                if (procedures[i].Id == appointment.ProcedureId)
                {
                    procedureCombo.SelectedIndex = i;
                }
            }

            datePicker.Value = appointment.Start.Date;
            timePicker.Value = DateTime.Today + appointment.Start.TimeOfDay;
            inPersonRadio.Checked = appointment.Type == AppointmentType.InPerson;
            virtualRadio.Checked = appointment.Type == AppointmentType.Virtual;
            reminderCheck.Checked = appointment.SendReminder;
            notesBox.Text = appointment.Notes ?? string.Empty;
            for (int i = 0; i < servicesList.Items.Count; i++)
            {
                if (appointment.Services.Contains((string)servicesList.Items[i]))
                {
                    servicesList.SetItemChecked(i, true);
                }
            }
        }

        private void UpdateEndLabel()
        {
            ProcedureDto procedure = SelectedProcedure;
            if (procedure == null)
            {
                endLabel.Text = "Seleccione un procedimiento";
                return;
            }

            DateTime end = SelectedStart.AddMinutes(procedure.DurationMinutes);
            DateTime occupiedEnd = end.AddMinutes(procedure.BufferAfterMinutes);
            endLabel.Text = "Termina " + end.ToString("HH:mm", AgendaFormatter.Culture) + " · ocupado hasta " + occupiedEnd.ToString("HH:mm", AgendaFormatter.Culture);
        }

        /// <summary>Returns a Spanish error message, or null when the input is valid.</summary>
        private string ValidateInput()
        {
            if (patientCombo.SelectedItem == null)
            {
                return "Seleccione un paciente (o cree uno nuevo).";
            }

            if (SelectedProcedure == null)
            {
                return "Seleccione un procedimiento.";
            }

            if (SelectedStart < DateTime.Now)
            {
                return "La cita no puede quedar en una fecha u hora pasada.";
            }

            return null;
        }

        private List<string> CheckedServices()
        {
            var services = new List<string>();
            foreach (object item in servicesList.CheckedItems)
            {
                services.Add((string)item);
            }

            return services;
        }

        private AppointmentType SelectedType()
        {
            return virtualRadio.Checked ? AppointmentType.Virtual : AppointmentType.InPerson;
        }

        private bool ConfirmSave()
        {
            var summary = new StringBuilder();
            summary.AppendLine("Paciente: " + ((PatientDto)patientCombo.SelectedItem).FullName);
            summary.AppendLine("Médico: " + _doctor.FullName);
            summary.AppendLine("Procedimiento: " + SelectedProcedure.Name);
            summary.AppendLine("Fecha: " + AgendaFormatter.FormatLongDate(SelectedStart));
            summary.AppendLine("Hora: " + SelectedStart.ToString("HH:mm", AgendaFormatter.Culture) + " (" + endLabel.Text + ")");
            string question = _editing == null ? "¿Confirmar la cita?" : "¿Confirmar los cambios de la cita?";
            return MessageBox.Show(this, question + "\n\n" + summary, "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ShowError(string message, DateTime? nextStart)
        {
            errorLabel.Text = message;
            _suggestedStart = nextStart;
            useNextButton.Visible = nextStart.HasValue;
            errorPanel.Visible = true;
        }

        private void ShowConflict(ScheduleConflictResponse conflict)
        {
            var text = new StringBuilder();
            text.AppendLine("Conflicto de horario: " + conflict.Message);
            foreach (ViolationDto violation in conflict.Violations)
            {
                text.AppendLine("• " + violation.Message);
            }

            if (conflict.NextAvailableStart.HasValue)
            {
                DateTime next = conflict.NextAvailableStart.Value;
                text.Append("Próximo horario libre: " + AgendaFormatter.FormatLongDate(next) + " a las " + next.ToString("HH:mm", AgendaFormatter.Culture));
            }

            ShowError(text.ToString(), conflict.NextAvailableStart);
        }

        private void SetBusy(bool busy)
        {
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            saveButton.Enabled = !busy;
            searchButton.Enabled = !busy && _editing == null;
            newPatientButton.Enabled = !busy && _editing == null;
            availabilityButton.Enabled = !busy;
        }

        private async Task LoadPatientsAsync(string search)
        {
            SetBusy(true);
            try
            {
                List<PatientDto> patients = await _api.SearchPatientsAsync(search, _lifetime.Token);
                patientCombo.Items.Clear();
                foreach (PatientDto patient in patients)
                {
                    patientCombo.Items.Add(patient);
                }

                if (patientCombo.Items.Count > 0)
                {
                    patientCombo.SelectedIndex = 0;
                }
                else
                {
                    ShowError("No se encontraron pacientes. Use «Nuevo paciente…» para registrarlo.", null);
                }
            }
            catch (ApiException ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo buscar pacientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void AppointmentForm_Shown(object sender, EventArgs e)
        {
            if (_api != null && _editing == null)
            {
                await LoadPatientsAsync(string.Empty);
            }
        }

        private async void searchButton_Click(object sender, EventArgs e)
        {
            errorPanel.Visible = false;
            await LoadPatientsAsync(patientSearchBox.Text.Trim());
        }

        private void newPatientButton_Click(object sender, EventArgs e)
        {
            using (var form = new PatientForm(_api))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.CreatedPatient != null)
                {
                    int index = patientCombo.Items.Add(form.CreatedPatient);
                    patientCombo.SelectedIndex = index;
                    errorPanel.Visible = false;
                }
            }
        }

        private void patientCombo_Format(object sender, ListControlConvertEventArgs e)
        {
            var patient = e.ListItem as PatientDto;
            if (patient != null)
            {
                e.Value = AgendaFormatter.FormatPatient(patient);
            }
        }

        private void procedureCombo_Format(object sender, ListControlConvertEventArgs e)
        {
            var procedure = e.ListItem as ProcedureDto;
            if (procedure != null)
            {
                e.Value = AgendaFormatter.FormatProcedure(procedure);
            }
        }

        private void StartInputsChanged(object sender, EventArgs e)
        {
            if (!_loadingInputs)
            {
                UpdateEndLabel();
            }
        }

        private void availabilityButton_Click(object sender, EventArgs e)
        {
            ProcedureDto procedure = SelectedProcedure;
            if (procedure == null)
            {
                ShowError("Seleccione un procedimiento para ver la disponibilidad.", null);
                return;
            }

            errorPanel.Visible = false;
            using (var form = new AvailabilityForm(_api, _doctor, _clinic, procedure, datePicker.Value.Date))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ApplyStart(form.SelectedStart);
                }
            }
        }

        private void ApplyStart(DateTime start)
        {
            _loadingInputs = true;
            datePicker.Value = start.Date;
            timePicker.Value = DateTime.Today + start.TimeOfDay;
            _loadingInputs = false;
            UpdateEndLabel();
        }

        private void useNextButton_Click(object sender, EventArgs e)
        {
            if (_suggestedStart.HasValue)
            {
                ApplyStart(_suggestedStart.Value);
                errorPanel.Visible = false;
            }
        }

        private async void saveButton_Click(object sender, EventArgs e)
        {
            errorPanel.Visible = false;
            string problem = ValidateInput();
            if (problem != null)
            {
                ShowError(problem, null);
                return;
            }

            if (!ConfirmSave())
            {
                return;
            }

            DateTime start = SelectedStart;
            string notes = notesBox.Text.Trim().Length == 0 ? null : notesBox.Text.Trim();
            SetBusy(true);
            try
            {
                if (_editing == null)
                {
                    var request = new CreateAppointmentRequest
                    {
                        DoctorId = _doctor.Id,
                        PatientId = ((PatientDto)patientCombo.SelectedItem).Id,
                        ProcedureId = SelectedProcedure.Id,
                        Start = start,
                        Type = SelectedType(),
                        SendReminder = reminderCheck.Checked,
                        Notes = notes,
                        Services = CheckedServices(),
                    };
                    await _api.CreateAppointmentAsync(request, _lifetime.Token);
                }
                else
                {
                    var request = new UpdateAppointmentRequest
                    {
                        ProcedureId = SelectedProcedure.Id,
                        Start = start,
                        Type = SelectedType(),
                        SendReminder = reminderCheck.Checked,
                        Notes = notes,
                        Services = CheckedServices(),
                    };
                    await _api.UpdateAppointmentAsync(_editing.Id, request, _lifetime.Token);
                }

                SavedStart = start;
                DialogResult = DialogResult.OK;
            }
            catch (ScheduleConflictException ex)
            {
                ShowConflict(ex.Conflict);
            }
            catch (ApiException ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo guardar la cita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>Cancels pending requests when the form closes.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _lifetime.Cancel();
            base.OnFormClosed(e);
        }
    }
}
