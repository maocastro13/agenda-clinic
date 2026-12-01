using System;
using System.Threading;
using System.Windows.Forms;
using AgendaClinic.Contracts;
using AgendaClinic.WinForms.Services;

namespace AgendaClinic.WinForms
{
    /// <summary>Dialog to register a new patient in the calling clinic.</summary>
    public partial class PatientForm : Form
    {
        private readonly ApiClient _api;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();

        /// <summary>Creates the form for the designer.</summary>
        public PatientForm()
        {
            InitializeComponent();
        }

        /// <summary>Creates the form.</summary>
        /// <param name="api">API client.</param>
        public PatientForm(ApiClient api)
            : this()
        {
            _api = api;
        }

        /// <summary>Patient created by the API after a successful save.</summary>
        public PatientDto CreatedPatient { get; private set; }

        /// <summary>Validates the required fields; returns true when all are valid.</summary>
        private bool ValidateFields()
        {
            bool valid = true;
            valid &= CheckRequired(nameBox, "El nombre completo es obligatorio.");
            valid &= CheckRequired(documentBox, "El documento es obligatorio.");
            valid &= CheckRequired(phoneBox, "El teléfono es obligatorio.");

            string email = emailBox.Text.Trim();
            if (email.Length > 0 && !LooksLikeEmail(email))
            {
                errorProvider.SetError(emailBox, "El correo no tiene un formato válido.");
                valid = false;
            }
            else
            {
                errorProvider.SetError(emailBox, string.Empty);
            }

            return valid;
        }

        private bool CheckRequired(TextBox box, string message)
        {
            if (string.IsNullOrWhiteSpace(box.Text))
            {
                errorProvider.SetError(box, message);
                return false;
            }

            errorProvider.SetError(box, string.Empty);
            return true;
        }

        private static bool LooksLikeEmail(string email)
        {
            int at = email.IndexOf('@');
            int dot = email.LastIndexOf('.');
            return at > 0 && dot > at + 1 && dot < email.Length - 1 && email.IndexOf(' ') < 0;
        }

        private async void saveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            var request = new CreatePatientRequest
            {
                FullName = nameBox.Text.Trim(),
                DocumentId = documentBox.Text.Trim(),
                Phone = phoneBox.Text.Trim(),
                Email = emailBox.Text.Trim().Length == 0 ? null : emailBox.Text.Trim(),
            };

            saveButton.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                CreatedPatient = await _api.CreatePatientAsync(request, _lifetime.Token);
                DialogResult = DialogResult.OK;
            }
            catch (ApiException ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo guardar el paciente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                saveButton.Enabled = true;
                Cursor = Cursors.Default;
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
