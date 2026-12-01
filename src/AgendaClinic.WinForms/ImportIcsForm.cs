using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using AgendaClinic.Contracts;
using AgendaClinic.WinForms.Services;

namespace AgendaClinic.WinForms
{
    /// <summary>Imports an iCalendar (.ics) file or URL as external busy blocks of a doctor.</summary>
    public partial class ImportIcsForm : Form
    {
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private readonly ApiClient _api;
        private readonly DoctorDto _doctor;
        private bool _originEdited;
        private bool _settingOrigin;

        /// <summary>Creates the form for the designer.</summary>
        public ImportIcsForm()
        {
            InitializeComponent();
        }

        /// <summary>Creates the form.</summary>
        /// <param name="api">API client.</param>
        /// <param name="doctor">Doctor whose agenda receives the blocks.</param>
        public ImportIcsForm(ApiClient api, DoctorDto doctor)
            : this()
        {
            _api = api;
            _doctor = doctor;
            doctorLabel.Text = "Médico: " + doctor.FullName;
        }

        /// <summary>Result of the import (valid when the dialog result is OK).</summary>
        public ImportIcsResult Result { get; private set; }

        /// <summary>Default origin: the file name or the URL host.</summary>
        private string SuggestOrigin(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return string.Empty;
            }

            if (fileRadio.Checked)
            {
                return Path.GetFileName(location.Trim());
            }

            Uri uri;
            return Uri.TryCreate(location.Trim(), UriKind.Absolute, out uri) ? uri.Host : string.Empty;
        }

        private void SetOrigin(string text)
        {
            _settingOrigin = true;
            originBox.Text = text;
            _settingOrigin = false;
        }

        private string ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(locationBox.Text))
            {
                return fileRadio.Checked ? "Seleccione un archivo .ics." : "Ingrese la dirección (URL) del calendario.";
            }

            if (urlRadio.Checked)
            {
                Uri uri;
                if (!Uri.TryCreate(locationBox.Text.Trim(), UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    return "La dirección debe comenzar con http:// o https://.";
                }
            }

            if (string.IsNullOrWhiteSpace(originBox.Text))
            {
                return "Indique el origen del calendario.";
            }

            return null;
        }

        private void modeRadio_CheckedChanged(object sender, EventArgs e)
        {
            bool file = fileRadio.Checked;
            locationLabel.Text = file ? "Archivo" : "Dirección (URL)";
            browseButton.Enabled = file;
            locationBox.Text = string.Empty;
            _originEdited = false;
            SetOrigin(string.Empty);
            errorLabel.Text = string.Empty;
        }

        private void locationBox_TextChanged(object sender, EventArgs e)
        {
            if (!_originEdited)
            {
                SetOrigin(SuggestOrigin(locationBox.Text));
            }
        }

        private void originBox_TextChanged(object sender, EventArgs e)
        {
            if (!_settingOrigin)
            {
                _originEdited = true;
            }
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Calendario iCalendar (*.ics)|*.ics";
                dialog.Title = "Seleccione el calendario";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    locationBox.Text = dialog.FileName;
                }
            }
        }

        private async void importButton_Click(object sender, EventArgs e)
        {
            errorLabel.Text = string.Empty;
            string problem = ValidateInput();
            if (problem != null)
            {
                errorLabel.Text = problem;
                return;
            }

            string question = "¿Importar el calendario «" + originBox.Text.Trim() + "» en la agenda de " + _doctor.FullName + "?\n\nLos bloques importados impiden reservar citas en esos horarios.";
            if (MessageBox.Show(this, question, "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            importButton.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                string content = fileRadio.Checked
                    ? IcsSource.ReadFile(locationBox.Text.Trim())
                    : await IcsSource.DownloadAsync(locationBox.Text.Trim(), _lifetime.Token);
                Result = await _api.ImportIcsAsync(_doctor.Id, originBox.Text.Trim(), content, _lifetime.Token);
                MessageBox.Show(this, "Se importaron " + Result.Imported + " bloques (se reemplazaron " + Result.Replaced + ").", "Importación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (IcsSourceException ex)
            {
                errorLabel.Text = ex.Message;
            }
            catch (ApiException ex)
            {
                errorLabel.Text = ex.Message;
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                importButton.Enabled = true;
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
