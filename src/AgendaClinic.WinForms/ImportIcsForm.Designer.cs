namespace AgendaClinic.WinForms
{
    partial class ImportIcsForm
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
            this.doctorLabel = new System.Windows.Forms.Label();
            this.sourceGroup = new System.Windows.Forms.GroupBox();
            this.fileRadio = new System.Windows.Forms.RadioButton();
            this.urlRadio = new System.Windows.Forms.RadioButton();
            this.locationLabel = new System.Windows.Forms.Label();
            this.locationBox = new System.Windows.Forms.TextBox();
            this.browseButton = new System.Windows.Forms.Button();
            this.originLabel = new System.Windows.Forms.Label();
            this.originBox = new System.Windows.Forms.TextBox();
            this.hintLabel = new System.Windows.Forms.Label();
            this.errorLabel = new System.Windows.Forms.Label();
            this.importButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.sourceGroup.SuspendLayout();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.titleLabel.Location = new System.Drawing.Point(12, 8);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(200, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Importar calendario";
            //
            // doctorLabel
            //
            this.doctorLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.doctorLabel.Location = new System.Drawing.Point(14, 44);
            this.doctorLabel.Name = "doctorLabel";
            this.doctorLabel.Size = new System.Drawing.Size(492, 18);
            this.doctorLabel.TabIndex = 1;
            this.doctorLabel.Text = "Médico";
            //
            // sourceGroup
            //
            this.sourceGroup.Controls.Add(this.urlRadio);
            this.sourceGroup.Controls.Add(this.fileRadio);
            this.sourceGroup.Location = new System.Drawing.Point(14, 70);
            this.sourceGroup.Name = "sourceGroup";
            this.sourceGroup.Size = new System.Drawing.Size(492, 52);
            this.sourceGroup.TabIndex = 2;
            this.sourceGroup.TabStop = false;
            this.sourceGroup.Text = "Fuente del calendario";
            //
            // fileRadio
            //
            this.fileRadio.AutoSize = true;
            this.fileRadio.Checked = true;
            this.fileRadio.Location = new System.Drawing.Point(14, 22);
            this.fileRadio.Name = "fileRadio";
            this.fileRadio.Size = new System.Drawing.Size(100, 19);
            this.fileRadio.TabIndex = 0;
            this.fileRadio.TabStop = true;
            this.fileRadio.Text = "Desde archivo";
            this.fileRadio.UseVisualStyleBackColor = true;
            this.fileRadio.CheckedChanged += new System.EventHandler(this.modeRadio_CheckedChanged);
            //
            // urlRadio
            //
            this.urlRadio.AutoSize = true;
            this.urlRadio.Location = new System.Drawing.Point(160, 22);
            this.urlRadio.Name = "urlRadio";
            this.urlRadio.Size = new System.Drawing.Size(88, 19);
            this.urlRadio.TabIndex = 1;
            this.urlRadio.Text = "Desde URL";
            this.urlRadio.UseVisualStyleBackColor = true;
            //
            // locationLabel
            //
            this.locationLabel.AutoSize = true;
            this.locationLabel.Location = new System.Drawing.Point(14, 134);
            this.locationLabel.Name = "locationLabel";
            this.locationLabel.Size = new System.Drawing.Size(50, 15);
            this.locationLabel.TabIndex = 3;
            this.locationLabel.Text = "Archivo";
            //
            // locationBox
            //
            this.locationBox.Location = new System.Drawing.Point(14, 152);
            this.locationBox.Name = "locationBox";
            this.locationBox.Size = new System.Drawing.Size(392, 23);
            this.locationBox.TabIndex = 4;
            this.locationBox.TextChanged += new System.EventHandler(this.locationBox_TextChanged);
            //
            // browseButton
            //
            this.browseButton.Location = new System.Drawing.Point(412, 151);
            this.browseButton.Name = "browseButton";
            this.browseButton.Size = new System.Drawing.Size(94, 25);
            this.browseButton.TabIndex = 5;
            this.browseButton.Text = "Examinar…";
            this.browseButton.UseVisualStyleBackColor = true;
            this.browseButton.Click += new System.EventHandler(this.browseButton_Click);
            //
            // originLabel
            //
            this.originLabel.AutoSize = true;
            this.originLabel.Location = new System.Drawing.Point(14, 188);
            this.originLabel.Name = "originLabel";
            this.originLabel.Size = new System.Drawing.Size(44, 15);
            this.originLabel.TabIndex = 6;
            this.originLabel.Text = "Origen";
            //
            // originBox
            //
            this.originBox.Location = new System.Drawing.Point(14, 206);
            this.originBox.MaxLength = 200;
            this.originBox.Name = "originBox";
            this.originBox.Size = new System.Drawing.Size(492, 23);
            this.originBox.TabIndex = 7;
            this.originBox.TextChanged += new System.EventHandler(this.originBox_TextChanged);
            //
            // hintLabel
            //
            this.hintLabel.ForeColor = System.Drawing.Color.Gray;
            this.hintLabel.Location = new System.Drawing.Point(14, 234);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(492, 34);
            this.hintLabel.TabIndex = 8;
            this.hintLabel.Text = "Al importar de nuevo el mismo origen se reemplazan los bloques que había traído antes.";
            //
            // errorLabel
            //
            this.errorLabel.ForeColor = System.Drawing.Color.FromArgb(192, 32, 38);
            this.errorLabel.Location = new System.Drawing.Point(14, 272);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new System.Drawing.Size(492, 34);
            this.errorLabel.TabIndex = 9;
            //
            // importButton
            //
            this.importButton.BackColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.importButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.importButton.ForeColor = System.Drawing.Color.White;
            this.importButton.Location = new System.Drawing.Point(306, 316);
            this.importButton.Name = "importButton";
            this.importButton.Size = new System.Drawing.Size(100, 34);
            this.importButton.TabIndex = 10;
            this.importButton.Text = "Importar";
            this.importButton.UseVisualStyleBackColor = false;
            this.importButton.Click += new System.EventHandler(this.importButton_Click);
            //
            // cancelButton
            //
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(412, 316);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(94, 34);
            this.cancelButton.TabIndex = 11;
            this.cancelButton.Text = "Cancelar";
            this.cancelButton.UseVisualStyleBackColor = true;
            //
            // ImportIcsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(520, 366);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.importButton);
            this.Controls.Add(this.errorLabel);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.originBox);
            this.Controls.Add(this.originLabel);
            this.Controls.Add(this.browseButton);
            this.Controls.Add(this.locationBox);
            this.Controls.Add(this.locationLabel);
            this.Controls.Add(this.sourceGroup);
            this.Controls.Add(this.doctorLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ImportIcsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Importar .ics";
            this.sourceGroup.ResumeLayout(false);
            this.sourceGroup.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label doctorLabel;
        private System.Windows.Forms.GroupBox sourceGroup;
        private System.Windows.Forms.RadioButton fileRadio;
        private System.Windows.Forms.RadioButton urlRadio;
        private System.Windows.Forms.Label locationLabel;
        private System.Windows.Forms.TextBox locationBox;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.Label originLabel;
        private System.Windows.Forms.TextBox originBox;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Label errorLabel;
        private System.Windows.Forms.Button importButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
