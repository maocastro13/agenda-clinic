using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using AgendaClinic.Contracts;
using AgendaClinic.WinForms.Presentation;
using AgendaClinic.WinForms.Services;

namespace AgendaClinic.WinForms
{
    /// <summary>Shows the free slots of a doctor for a day and a procedure, before trying to book.</summary>
    public partial class AvailabilityForm : Form
    {
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private readonly List<DateTime> _slots = new List<DateTime>();
        private ApiClient _api;
        private DoctorDto _doctor;
        private ClinicDto _clinic;
        private ProcedureDto _procedure;
        private DateTime _initialDate = DateTime.Today;

        /// <summary>Creates the form for the designer.</summary>
        public AvailabilityForm()
        {
            InitializeComponent();
        }

        /// <summary>Creates the form.</summary>
        /// <param name="api">API client.</param>
        /// <param name="doctor">Doctor.</param>
        /// <param name="clinic">Calling clinic.</param>
        /// <param name="procedure">Procedure to book.</param>
        /// <param name="date">Initial day.</param>
        public AvailabilityForm(ApiClient api, DoctorDto doctor, ClinicDto clinic, ProcedureDto procedure, DateTime date)
            : this()
        {
            _api = api;
            _doctor = doctor;
            _clinic = clinic;
            _procedure = procedure;
            _initialDate = date.Date < DateTime.Today ? DateTime.Today : date.Date;
            headerLabel.Text = doctor.FullName + "\n" + AgendaFormatter.FormatProcedure(procedure);
            monthCalendar.MinDate = DateTime.Today;
            monthCalendar.SetDate(_initialDate);
        }

        /// <summary>Start time chosen by the user (valid when the result is OK).</summary>
        public DateTime SelectedStart { get; private set; }

        private async System.Threading.Tasks.Task LoadSlotsAsync()
        {
            DateTime date = monthCalendar.SelectionStart.Date;
            selectButton.Enabled = false;
            summaryLabel.Text = "Cargando…";
            summaryLabel.ForeColor = Color.DimGray;
            Cursor = Cursors.WaitCursor;
            try
            {
                AvailabilityDto availability = await _api.GetAvailabilityAsync(_doctor.Id, date, _procedure.Id, _clinic.Id, _lifetime.Token);
                if (monthCalendar.SelectionStart.Date != date)
                {
                    return;
                }

                _slots.Clear();
                _slots.AddRange(availability.Slots);
                slotsList.Items.Clear();
                foreach (DateTime slot in _slots)
                {
                    slotsList.Items.Add(AgendaFormatter.FormatSlot(slot, _procedure));
                }

                ShowSummary(_slots.Count);
                if (_slots.Count > 0)
                {
                    slotsList.SelectedIndex = 0;
                }

                selectButton.Enabled = _slots.Count > 0;
            }
            catch (ApiException ex)
            {
                summaryLabel.Text = ex.Message;
                summaryLabel.ForeColor = ColorHelper.ErrorRed;
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ShowSummary(int count)
        {
            switch (count)
            {
                case 0:
                    summaryLabel.Text = "Sin horarios libres este día";
                    summaryLabel.ForeColor = ColorHelper.ErrorRed;
                    break;
                case 1:
                    summaryLabel.Text = "1 horario libre";
                    summaryLabel.ForeColor = ColorHelper.Blue;
                    break;
                default:
                    summaryLabel.Text = count + " horarios libres";
                    summaryLabel.ForeColor = ColorHelper.Blue;
                    break;
            }
        }

        private void ConfirmSelection()
        {
            int index = slotsList.SelectedIndex;
            if (index < 0 || index >= _slots.Count)
            {
                MessageBox.Show(this, "Seleccione un horario de la lista.", "Disponibilidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SelectedStart = _slots[index];
            DialogResult = DialogResult.OK;
        }

        private async void AvailabilityForm_Shown(object sender, EventArgs e)
        {
            if (_api != null)
            {
                await LoadSlotsAsync();
            }
        }

        private async void monthCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (_api != null && Visible)
            {
                await LoadSlotsAsync();
            }
        }

        private void slotsList_DoubleClick(object sender, EventArgs e)
        {
            if (slotsList.SelectedIndex >= 0)
            {
                ConfirmSelection();
            }
        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            ConfirmSelection();
        }

        /// <summary>Cancels pending requests when the form closes.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _lifetime.Cancel();
            base.OnFormClosed(e);
        }
    }
}
