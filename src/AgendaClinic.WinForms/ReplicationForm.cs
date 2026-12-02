using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgendaClinic.Contracts;
using AgendaClinic.WinForms.Presentation;
using AgendaClinic.WinForms.Services;

namespace AgendaClinic.WinForms
{
    /// <summary>Manual replication queue for external clinics without integration.</summary>
    public partial class ReplicationForm : Form
    {
        private const int MaxPayloadPreview = 80;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private readonly List<ReplicationTaskDto> _tasks = new List<ReplicationTaskDto>();
        private readonly ApiClient _api;
        private bool _loading;

        /// <summary>Creates the form for the designer.</summary>
        public ReplicationForm()
        {
            InitializeComponent();
        }

        /// <summary>Creates the form.</summary>
        /// <param name="api">API client.</param>
        public ReplicationForm(ApiClient api)
            : this()
        {
            _api = api;
        }

        /// <summary>Spanish label of the action.</summary>
        private static string ActionLabel(ReplicationActionKind action)
        {
            switch (action)
            {
                case ReplicationActionKind.Create: return "Crear";
                case ReplicationActionKind.Move: return "Mover";
                default: return "Cancelar";
            }
        }

        private static string FormatTask(ReplicationTaskDto task)
        {
            string payload = task.Payload.Replace("\r", " ").Replace("\n", " ").Trim();
            string prefix = "Replicar en " + task.TargetExternalClinic + ": ";
            if (payload.StartsWith(prefix, StringComparison.Ordinal))
            {
                // The clinic is already shown before the dash; keep only what must be done.
                payload = payload.Substring(prefix.Length);
            }

            if (payload.Length > MaxPayloadPreview)
            {
                payload = payload.Substring(0, MaxPayloadPreview) + "…";
            }

            return "[" + ActionLabel(task.Action) + "] " + task.CreatedAt.ToString("dd/MM HH:mm", AgendaFormatter.Culture)
                + " · " + task.TargetExternalClinic + " — " + payload;
        }

        private async Task LoadTasksAsync()
        {
            Cursor = Cursors.WaitCursor;
            _loading = true;
            try
            {
                List<ReplicationTaskDto> tasks = await _api.GetReplicationTasksAsync(pendingOnlyCheck.Checked, _lifetime.Token);
                _tasks.Clear();
                _tasks.AddRange(tasks);
                tasksList.Items.Clear();
                foreach (ReplicationTaskDto task in _tasks)
                {
                    tasksList.Items.Add(FormatTask(task), task.Done);
                }

                payloadBox.Text = string.Empty;
                UpdateCounter();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo cargar la cola", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                _loading = false;
                Cursor = Cursors.Default;
            }
        }

        private void UpdateCounter()
        {
            int pending = 0;
            foreach (ReplicationTaskDto task in _tasks)
            {
                if (!task.Done)
                {
                    pending++;
                }
            }

            counterLabel.Text = pending == 1 ? "1 pendiente" : pending + " pendientes";
        }

        private async Task SetDoneAsync(int index, bool done)
        {
            if (index < 0 || index >= _tasks.Count)
            {
                return;
            }

            ReplicationTaskDto task = _tasks[index];
            try
            {
                ReplicationTaskDto updated = await _api.SetReplicationDoneAsync(task.Id, done, _lifetime.Token);
                task.Done = updated.Done;
                task.DoneAt = updated.DoneAt;
                UpdateCounter();
            }
            catch (ApiException ex)
            {
                RevertCheck(index, !done);
                MessageBox.Show(this, ex.Message, "No se pudo actualizar la tarea", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void RevertCheck(int index, bool value)
        {
            _loading = true;
            tasksList.SetItemChecked(index, value);
            _loading = false;
        }

        private async void ReplicationForm_Shown(object sender, EventArgs e)
        {
            if (_api != null)
            {
                await LoadTasksAsync();
            }
        }

        private async void pendingOnlyCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (_api != null)
            {
                await LoadTasksAsync();
            }
        }

        private async void refreshButton_Click(object sender, EventArgs e)
        {
            await LoadTasksAsync();
        }

        private void tasksList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = tasksList.SelectedIndex;
            payloadBox.Text = index >= 0 && index < _tasks.Count ? _tasks[index].Payload : string.Empty;
        }

        private void tasksList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_loading)
            {
                return;
            }

            // The check state is only committed after this event, so the API call runs afterwards.
            int index = e.Index;
            bool done = e.NewValue == CheckState.Checked;
            BeginInvoke(new Action(async () => await SetDoneAsync(index, done)));
        }

        private void copyButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(payloadBox.Text))
            {
                MessageBox.Show(this, "Seleccione una tarea de la lista.", "Cola de replicación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Clipboard.SetText(payloadBox.Text);
                counterLabel.Text = "Datos copiados";
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "No se pudo acceder al portapapeles.", "Cola de replicación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
