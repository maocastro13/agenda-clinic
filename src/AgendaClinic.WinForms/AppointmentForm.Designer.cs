namespace AgendaClinic.WinForms
{
    partial class AppointmentForm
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
            this.patientLabel = new System.Windows.Forms.Label();
            this.patientSearchBox = new System.Windows.Forms.TextBox();
            this.searchButton = new System.Windows.Forms.Button();
            this.patientCombo = new System.Windows.Forms.ComboBox();
            this.newPatientButton = new System.Windows.Forms.Button();
            this.procedureLabel = new System.Windows.Forms.Label();
            this.procedureCombo = new System.Windows.Forms.ComboBox();
            this.dateLabel = new System.Windows.Forms.Label();
            this.datePicker = new System.Windows.Forms.DateTimePicker();
            this.timeLabel = new System.Windows.Forms.Label();
            this.timePicker = new System.Windows.Forms.DateTimePicker();
            this.availabilityButton = new System.Windows.Forms.Button();
            this.endLabel = new System.Windows.Forms.Label();
            this.typeGroup = new System.Windows.Forms.GroupBox();
            this.inPersonRadio = new System.Windows.Forms.RadioButton();
            this.virtualRadio = new System.Windows.Forms.RadioButton();
            this.reminderCheck = new System.Windows.Forms.CheckBox();
            this.servicesLabel = new System.Windows.Forms.Label();
            this.servicesList = new System.Windows.Forms.CheckedListBox();
            this.notesLabel = new System.Windows.Forms.Label();
            this.notesBox = new System.Windows.Forms.TextBox();
            this.errorPanel = new System.Windows.Forms.Panel();
            this.errorLabel = new System.Windows.Forms.Label();
            this.useNextButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.typeGroup.SuspendLayout();
            this.errorPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.titleLabel.Location = new System.Drawing.Point(12, 8);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(135, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Nueva cita";
            //
            // doctorLabel
            //
            this.doctorLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.doctorLabel.Location = new System.Drawing.Point(14, 44);
            this.doctorLabel.Name = "doctorLabel";
            this.doctorLabel.Size = new System.Drawing.Size(826, 18);
            this.doctorLabel.TabIndex = 1;
            this.doctorLabel.Text = "Médico";
            //
            // patientLabel
            //
            this.patientLabel.AutoSize = true;
            this.patientLabel.Location = new System.Drawing.Point(14, 72);
            this.patientLabel.Name = "patientLabel";
            this.patientLabel.Size = new System.Drawing.Size(51, 15);
            this.patientLabel.TabIndex = 2;
            this.patientLabel.Text = "Paciente";
            //
            // patientSearchBox
            //
            this.patientSearchBox.Location = new System.Drawing.Point(14, 90);
            this.patientSearchBox.Name = "patientSearchBox";
            this.patientSearchBox.Size = new System.Drawing.Size(250, 23);
            this.patientSearchBox.TabIndex = 3;
            //
            // searchButton
            //
            this.searchButton.Location = new System.Drawing.Point(270, 89);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(80, 25);
            this.searchButton.TabIndex = 4;
            this.searchButton.Text = "Buscar";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            //
            // patientCombo
            //
            this.patientCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.patientCombo.FormattingEnabled = true;
            this.patientCombo.Location = new System.Drawing.Point(14, 122);
            this.patientCombo.Name = "patientCombo";
            this.patientCombo.Size = new System.Drawing.Size(280, 23);
            this.patientCombo.TabIndex = 5;
            this.patientCombo.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.patientCombo_Format);
            //
            // newPatientButton
            //
            this.newPatientButton.Location = new System.Drawing.Point(300, 121);
            this.newPatientButton.Name = "newPatientButton";
            this.newPatientButton.Size = new System.Drawing.Size(124, 25);
            this.newPatientButton.TabIndex = 6;
            this.newPatientButton.Text = "Nuevo paciente…";
            this.newPatientButton.UseVisualStyleBackColor = true;
            this.newPatientButton.Click += new System.EventHandler(this.newPatientButton_Click);
            //
            // procedureLabel
            //
            this.procedureLabel.AutoSize = true;
            this.procedureLabel.Location = new System.Drawing.Point(14, 158);
            this.procedureLabel.Name = "procedureLabel";
            this.procedureLabel.Size = new System.Drawing.Size(81, 15);
            this.procedureLabel.TabIndex = 7;
            this.procedureLabel.Text = "Procedimiento";
            //
            // procedureCombo
            //
            this.procedureCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.procedureCombo.FormattingEnabled = true;
            this.procedureCombo.Location = new System.Drawing.Point(14, 176);
            this.procedureCombo.Name = "procedureCombo";
            this.procedureCombo.Size = new System.Drawing.Size(410, 23);
            this.procedureCombo.TabIndex = 8;
            this.procedureCombo.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.procedureCombo_Format);
            this.procedureCombo.SelectedIndexChanged += new System.EventHandler(this.StartInputsChanged);
            //
            // dateLabel
            //
            this.dateLabel.AutoSize = true;
            this.dateLabel.Location = new System.Drawing.Point(14, 212);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(40, 15);
            this.dateLabel.TabIndex = 9;
            this.dateLabel.Text = "Fecha";
            //
            // datePicker
            //
            this.datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePicker.Location = new System.Drawing.Point(14, 230);
            this.datePicker.Name = "datePicker";
            this.datePicker.Size = new System.Drawing.Size(140, 23);
            this.datePicker.TabIndex = 10;
            this.datePicker.ValueChanged += new System.EventHandler(this.StartInputsChanged);
            //
            // timeLabel
            //
            this.timeLabel.AutoSize = true;
            this.timeLabel.Location = new System.Drawing.Point(164, 212);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(34, 15);
            this.timeLabel.TabIndex = 11;
            this.timeLabel.Text = "Hora";
            //
            // timePicker
            //
            this.timePicker.CustomFormat = "HH:mm";
            this.timePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.timePicker.Location = new System.Drawing.Point(164, 230);
            this.timePicker.Name = "timePicker";
            this.timePicker.ShowUpDown = true;
            this.timePicker.Size = new System.Drawing.Size(80, 23);
            this.timePicker.TabIndex = 12;
            this.timePicker.ValueChanged += new System.EventHandler(this.StartInputsChanged);
            //
            // availabilityButton
            //
            this.availabilityButton.Location = new System.Drawing.Point(254, 229);
            this.availabilityButton.Name = "availabilityButton";
            this.availabilityButton.Size = new System.Drawing.Size(170, 25);
            this.availabilityButton.TabIndex = 13;
            this.availabilityButton.Text = "Ver disponibilidad…";
            this.availabilityButton.UseVisualStyleBackColor = true;
            this.availabilityButton.Click += new System.EventHandler(this.availabilityButton_Click);
            //
            // endLabel
            //
            this.endLabel.ForeColor = System.Drawing.Color.DimGray;
            this.endLabel.Location = new System.Drawing.Point(14, 262);
            this.endLabel.Name = "endLabel";
            this.endLabel.Size = new System.Drawing.Size(410, 18);
            this.endLabel.TabIndex = 14;
            this.endLabel.Text = "Seleccione un procedimiento";
            //
            // typeGroup
            //
            this.typeGroup.Controls.Add(this.virtualRadio);
            this.typeGroup.Controls.Add(this.inPersonRadio);
            this.typeGroup.Location = new System.Drawing.Point(14, 288);
            this.typeGroup.Name = "typeGroup";
            this.typeGroup.Size = new System.Drawing.Size(250, 52);
            this.typeGroup.TabIndex = 15;
            this.typeGroup.TabStop = false;
            this.typeGroup.Text = "Tipo de cita";
            //
            // inPersonRadio
            //
            this.inPersonRadio.AutoSize = true;
            this.inPersonRadio.Checked = true;
            this.inPersonRadio.Location = new System.Drawing.Point(14, 22);
            this.inPersonRadio.Name = "inPersonRadio";
            this.inPersonRadio.Size = new System.Drawing.Size(81, 19);
            this.inPersonRadio.TabIndex = 0;
            this.inPersonRadio.TabStop = true;
            this.inPersonRadio.Text = "Presencial";
            this.inPersonRadio.UseVisualStyleBackColor = true;
            //
            // virtualRadio
            //
            this.virtualRadio.AutoSize = true;
            this.virtualRadio.Location = new System.Drawing.Point(130, 22);
            this.virtualRadio.Name = "virtualRadio";
            this.virtualRadio.Size = new System.Drawing.Size(61, 19);
            this.virtualRadio.TabIndex = 1;
            this.virtualRadio.Text = "Virtual";
            this.virtualRadio.UseVisualStyleBackColor = true;
            //
            // reminderCheck
            //
            this.reminderCheck.AutoSize = true;
            this.reminderCheck.Checked = true;
            this.reminderCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.reminderCheck.Location = new System.Drawing.Point(280, 308);
            this.reminderCheck.Name = "reminderCheck";
            this.reminderCheck.Size = new System.Drawing.Size(130, 19);
            this.reminderCheck.TabIndex = 16;
            this.reminderCheck.Text = "Enviar recordatorio";
            this.reminderCheck.UseVisualStyleBackColor = true;
            //
            // servicesLabel
            //
            this.servicesLabel.AutoSize = true;
            this.servicesLabel.Location = new System.Drawing.Point(444, 72);
            this.servicesLabel.Name = "servicesLabel";
            this.servicesLabel.Size = new System.Drawing.Size(120, 15);
            this.servicesLabel.TabIndex = 17;
            this.servicesLabel.Text = "Servicios adicionales";
            //
            // servicesList
            //
            this.servicesList.CheckOnClick = true;
            this.servicesList.FormattingEnabled = true;
            this.servicesList.Location = new System.Drawing.Point(444, 90);
            this.servicesList.Name = "servicesList";
            this.servicesList.Size = new System.Drawing.Size(400, 94);
            this.servicesList.TabIndex = 18;
            //
            // notesLabel
            //
            this.notesLabel.AutoSize = true;
            this.notesLabel.Location = new System.Drawing.Point(444, 194);
            this.notesLabel.Name = "notesLabel";
            this.notesLabel.Size = new System.Drawing.Size(41, 15);
            this.notesLabel.TabIndex = 19;
            this.notesLabel.Text = "Notas";
            //
            // notesBox
            //
            this.notesBox.Location = new System.Drawing.Point(444, 212);
            this.notesBox.Multiline = true;
            this.notesBox.Name = "notesBox";
            this.notesBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.notesBox.Size = new System.Drawing.Size(400, 46);
            this.notesBox.TabIndex = 20;
            //
            // errorPanel
            //
            this.errorPanel.BackColor = System.Drawing.Color.FromArgb(253, 236, 236);
            this.errorPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errorPanel.Controls.Add(this.errorLabel);
            this.errorPanel.Controls.Add(this.useNextButton);
            this.errorPanel.Location = new System.Drawing.Point(444, 268);
            this.errorPanel.Name = "errorPanel";
            this.errorPanel.Size = new System.Drawing.Size(400, 116);
            this.errorPanel.TabIndex = 21;
            this.errorPanel.Visible = false;
            //
            // errorLabel
            //
            this.errorLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.errorLabel.ForeColor = System.Drawing.Color.FromArgb(192, 32, 38);
            this.errorLabel.Location = new System.Drawing.Point(0, 0);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Padding = new System.Windows.Forms.Padding(6);
            this.errorLabel.Size = new System.Drawing.Size(398, 82);
            this.errorLabel.TabIndex = 0;
            //
            // useNextButton
            //
            this.useNextButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.useNextButton.Location = new System.Drawing.Point(0, 82);
            this.useNextButton.Name = "useNextButton";
            this.useNextButton.Size = new System.Drawing.Size(398, 32);
            this.useNextButton.TabIndex = 1;
            this.useNextButton.Text = "Usar próximo horario libre";
            this.useNextButton.UseVisualStyleBackColor = true;
            this.useNextButton.Visible = false;
            this.useNextButton.Click += new System.EventHandler(this.useNextButton_Click);
            //
            // saveButton
            //
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.Location = new System.Drawing.Point(638, 396);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(100, 34);
            this.saveButton.TabIndex = 22;
            this.saveButton.Text = "Guardar";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            //
            // cancelButton
            //
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(744, 396);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(96, 34);
            this.cancelButton.TabIndex = 23;
            this.cancelButton.Text = "Cancelar";
            this.cancelButton.UseVisualStyleBackColor = true;
            //
            // AppointmentForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(858, 444);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.errorPanel);
            this.Controls.Add(this.notesBox);
            this.Controls.Add(this.notesLabel);
            this.Controls.Add(this.servicesList);
            this.Controls.Add(this.servicesLabel);
            this.Controls.Add(this.reminderCheck);
            this.Controls.Add(this.typeGroup);
            this.Controls.Add(this.endLabel);
            this.Controls.Add(this.availabilityButton);
            this.Controls.Add(this.timePicker);
            this.Controls.Add(this.timeLabel);
            this.Controls.Add(this.datePicker);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.procedureCombo);
            this.Controls.Add(this.procedureLabel);
            this.Controls.Add(this.newPatientButton);
            this.Controls.Add(this.patientCombo);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.patientSearchBox);
            this.Controls.Add(this.patientLabel);
            this.Controls.Add(this.doctorLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AppointmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cita";
            this.Shown += new System.EventHandler(this.AppointmentForm_Shown);
            this.typeGroup.ResumeLayout(false);
            this.typeGroup.PerformLayout();
            this.errorPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label doctorLabel;
        private System.Windows.Forms.Label patientLabel;
        private System.Windows.Forms.TextBox patientSearchBox;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.ComboBox patientCombo;
        private System.Windows.Forms.Button newPatientButton;
        private System.Windows.Forms.Label procedureLabel;
        private System.Windows.Forms.ComboBox procedureCombo;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.DateTimePicker datePicker;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.DateTimePicker timePicker;
        private System.Windows.Forms.Button availabilityButton;
        private System.Windows.Forms.Label endLabel;
        private System.Windows.Forms.GroupBox typeGroup;
        private System.Windows.Forms.RadioButton inPersonRadio;
        private System.Windows.Forms.RadioButton virtualRadio;
        private System.Windows.Forms.CheckBox reminderCheck;
        private System.Windows.Forms.Label servicesLabel;
        private System.Windows.Forms.CheckedListBox servicesList;
        private System.Windows.Forms.Label notesLabel;
        private System.Windows.Forms.TextBox notesBox;
        private System.Windows.Forms.Panel errorPanel;
        private System.Windows.Forms.Label errorLabel;
        private System.Windows.Forms.Button useNextButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
