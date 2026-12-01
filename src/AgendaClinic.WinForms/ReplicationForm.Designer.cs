namespace AgendaClinic.WinForms
{
    partial class ReplicationForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.infoLabel = new System.Windows.Forms.Label();
            this.pendingOnlyCheck = new System.Windows.Forms.CheckBox();
            this.counterLabel = new System.Windows.Forms.Label();
            this.tasksList = new System.Windows.Forms.CheckedListBox();
            this.payloadLabel = new System.Windows.Forms.Label();
            this.payloadBox = new System.Windows.Forms.TextBox();
            this.copyButton = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.titleLabel.Location = new System.Drawing.Point(12, 8);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(220, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Cola de replicación";
            //
            // infoLabel
            //
            this.infoLabel.Location = new System.Drawing.Point(14, 44);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(692, 34);
            this.infoLabel.TabIndex = 1;
            this.infoLabel.Text = "Clínicas externas sin integración: replique cada cambio a mano y márquelo como hecho.";
            //
            // pendingOnlyCheck
            //
            this.pendingOnlyCheck.AutoSize = true;
            this.pendingOnlyCheck.Checked = true;
            this.pendingOnlyCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.pendingOnlyCheck.Location = new System.Drawing.Point(14, 84);
            this.pendingOnlyCheck.Name = "pendingOnlyCheck";
            this.pendingOnlyCheck.Size = new System.Drawing.Size(160, 19);
            this.pendingOnlyCheck.TabIndex = 2;
            this.pendingOnlyCheck.Text = "Mostrar solo pendientes";
            this.pendingOnlyCheck.UseVisualStyleBackColor = true;
            this.pendingOnlyCheck.CheckedChanged += new System.EventHandler(this.pendingOnlyCheck_CheckedChanged);
            //
            // counterLabel
            //
            this.counterLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.counterLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.counterLabel.Location = new System.Drawing.Point(500, 85);
            this.counterLabel.Name = "counterLabel";
            this.counterLabel.Size = new System.Drawing.Size(206, 18);
            this.counterLabel.TabIndex = 3;
            this.counterLabel.Text = "0 pendientes";
            this.counterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tasksList
            //
            this.tasksList.FormattingEnabled = true;
            this.tasksList.HorizontalScrollbar = true;
            this.tasksList.Location = new System.Drawing.Point(14, 110);
            this.tasksList.Name = "tasksList";
            this.tasksList.Size = new System.Drawing.Size(692, 184);
            this.tasksList.TabIndex = 4;
            this.tasksList.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.tasksList_ItemCheck);
            this.tasksList.SelectedIndexChanged += new System.EventHandler(this.tasksList_SelectedIndexChanged);
            //
            // payloadLabel
            //
            this.payloadLabel.AutoSize = true;
            this.payloadLabel.Location = new System.Drawing.Point(14, 304);
            this.payloadLabel.Name = "payloadLabel";
            this.payloadLabel.Size = new System.Drawing.Size(150, 15);
            this.payloadLabel.TabIndex = 5;
            this.payloadLabel.Text = "Datos para replicar";
            //
            // payloadBox
            //
            this.payloadBox.Location = new System.Drawing.Point(14, 322);
            this.payloadBox.Multiline = true;
            this.payloadBox.Name = "payloadBox";
            this.payloadBox.ReadOnly = true;
            this.payloadBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.payloadBox.Size = new System.Drawing.Size(692, 70);
            this.payloadBox.TabIndex = 6;
            //
            // copyButton
            //
            this.copyButton.Location = new System.Drawing.Point(14, 404);
            this.copyButton.Name = "copyButton";
            this.copyButton.Size = new System.Drawing.Size(120, 32);
            this.copyButton.TabIndex = 7;
            this.copyButton.Text = "Copiar datos";
            this.copyButton.UseVisualStyleBackColor = true;
            this.copyButton.Click += new System.EventHandler(this.copyButton_Click);
            //
            // refreshButton
            //
            this.refreshButton.Location = new System.Drawing.Point(142, 404);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(120, 32);
            this.refreshButton.TabIndex = 8;
            this.refreshButton.Text = "Actualizar";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            //
            // closeButton
            //
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.Location = new System.Drawing.Point(586, 404);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(120, 32);
            this.closeButton.TabIndex = 9;
            this.closeButton.Text = "Cerrar";
            this.closeButton.UseVisualStyleBackColor = true;
            //
            // ReplicationForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(720, 452);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.copyButton);
            this.Controls.Add(this.payloadBox);
            this.Controls.Add(this.payloadLabel);
            this.Controls.Add(this.tasksList);
            this.Controls.Add(this.counterLabel);
            this.Controls.Add(this.pendingOnlyCheck);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReplicationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cola de replicación";
            this.Shown += new System.EventHandler(this.ReplicationForm_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.CheckBox pendingOnlyCheck;
        private System.Windows.Forms.Label counterLabel;
        private System.Windows.Forms.CheckedListBox tasksList;
        private System.Windows.Forms.Label payloadLabel;
        private System.Windows.Forms.TextBox payloadBox;
        private System.Windows.Forms.Button copyButton;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button closeButton;
    }
}
