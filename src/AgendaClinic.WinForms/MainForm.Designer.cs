namespace AgendaClinic.WinForms
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.clinicLabel = new System.Windows.Forms.Label();
            this.clinicCombo = new System.Windows.Forms.ComboBox();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.doctorSectionLabel = new System.Windows.Forms.Label();
            this.doctorCombo = new System.Windows.Forms.ComboBox();
            this.doctorPhoto = new System.Windows.Forms.PictureBox();
            this.specialtyLabel = new System.Windows.Forms.Label();
            this.workingDaysLabel = new System.Windows.Forms.Label();
            this.showBusyCheck = new System.Windows.Forms.CheckBox();
            this.icsLink = new System.Windows.Forms.LinkLabel();
            this.readmeLink = new System.Windows.Forms.LinkLabel();
            this.replicationButton = new System.Windows.Forms.Button();
            this.importButton = new System.Windows.Forms.Button();
            this.legendTitleLabel = new System.Windows.Forms.Label();
            this.legendOwnLabel = new System.Windows.Forms.Label();
            this.legendOtherLabel = new System.Windows.Forms.Label();
            this.legendExternalLabel = new System.Windows.Forms.Label();
            this.legendConflictLabel = new System.Windows.Forms.Label();
            this.centerPanel = new System.Windows.Forms.Panel();
            this.agendaList = new System.Windows.Forms.ListBox();
            this.buttonsPanel = new System.Windows.Forms.Panel();
            this.newButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.cancelAppointmentButton = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.dateLabel = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.realtimeLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.pollingTimer = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.doctorPhoto)).BeginInit();
            this.centerPanel.SuspendLayout();
            this.buttonsPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.headerPanel.Controls.Add(this.clinicCombo);
            this.headerPanel.Controls.Add(this.clinicLabel);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.logoBox);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1100, 64);
            this.headerPanel.TabIndex = 0;
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(12, 8);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(48, 48);
            this.logoBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoBox.TabIndex = 0;
            this.logoBox.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(70, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(150, 30);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "AgendaClinic";
            // 
            // clinicLabel
            // 
            this.clinicLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clinicLabel.AutoSize = true;
            this.clinicLabel.ForeColor = System.Drawing.Color.White;
            this.clinicLabel.Location = new System.Drawing.Point(770, 23);
            this.clinicLabel.Name = "clinicLabel";
            this.clinicLabel.Size = new System.Drawing.Size(75, 15);
            this.clinicLabel.TabIndex = 2;
            this.clinicLabel.Text = "Actuar como:";
            // 
            // clinicCombo
            // 
            this.clinicCombo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clinicCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.clinicCombo.FormattingEnabled = true;
            this.clinicCombo.Location = new System.Drawing.Point(856, 20);
            this.clinicCombo.Name = "clinicCombo";
            this.clinicCombo.Size = new System.Drawing.Size(230, 23);
            this.clinicCombo.TabIndex = 3;
            this.clinicCombo.SelectedIndexChanged += new System.EventHandler(this.clinicCombo_SelectedIndexChanged);
            // 
            // leftPanel
            // 
            this.leftPanel.BackColor = System.Drawing.Color.White;
            this.leftPanel.Controls.Add(this.legendConflictLabel);
            this.leftPanel.Controls.Add(this.legendExternalLabel);
            this.leftPanel.Controls.Add(this.legendOtherLabel);
            this.leftPanel.Controls.Add(this.legendOwnLabel);
            this.leftPanel.Controls.Add(this.legendTitleLabel);
            this.leftPanel.Controls.Add(this.importButton);
            this.leftPanel.Controls.Add(this.replicationButton);
            this.leftPanel.Controls.Add(this.readmeLink);
            this.leftPanel.Controls.Add(this.icsLink);
            this.leftPanel.Controls.Add(this.showBusyCheck);
            this.leftPanel.Controls.Add(this.workingDaysLabel);
            this.leftPanel.Controls.Add(this.specialtyLabel);
            this.leftPanel.Controls.Add(this.doctorPhoto);
            this.leftPanel.Controls.Add(this.doctorCombo);
            this.leftPanel.Controls.Add(this.doctorSectionLabel);
            this.leftPanel.Controls.Add(this.monthCalendar);
            this.leftPanel.AutoScroll = true;
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 64);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new System.Drawing.Size(300, 614);
            this.leftPanel.TabIndex = 1;
            // 
            // monthCalendar
            // 
            this.monthCalendar.Location = new System.Drawing.Point(12, 12);
            this.monthCalendar.MaxSelectionCount = 1;
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 0;
            this.monthCalendar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar_DateChanged);
            // 
            // doctorSectionLabel
            // 
            this.doctorSectionLabel.AutoSize = true;
            this.doctorSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.doctorSectionLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.doctorSectionLabel.Location = new System.Drawing.Point(12, 192);
            this.doctorSectionLabel.Name = "doctorSectionLabel";
            this.doctorSectionLabel.Size = new System.Drawing.Size(55, 20);
            this.doctorSectionLabel.TabIndex = 1;
            this.doctorSectionLabel.Text = "Médico";
            // 
            // doctorCombo
            // 
            this.doctorCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.doctorCombo.FormattingEnabled = true;
            this.doctorCombo.Location = new System.Drawing.Point(12, 218);
            this.doctorCombo.Name = "doctorCombo";
            this.doctorCombo.Size = new System.Drawing.Size(270, 23);
            this.doctorCombo.TabIndex = 2;
            this.doctorCombo.SelectedIndexChanged += new System.EventHandler(this.doctorCombo_SelectedIndexChanged);
            // 
            // doctorPhoto
            // 
            this.doctorPhoto.Location = new System.Drawing.Point(12, 254);
            this.doctorPhoto.Name = "doctorPhoto";
            this.doctorPhoto.Size = new System.Drawing.Size(72, 72);
            this.doctorPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.doctorPhoto.TabIndex = 3;
            this.doctorPhoto.TabStop = false;
            // 
            // specialtyLabel
            // 
            this.specialtyLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.specialtyLabel.Location = new System.Drawing.Point(92, 258);
            this.specialtyLabel.Name = "specialtyLabel";
            this.specialtyLabel.Size = new System.Drawing.Size(190, 36);
            this.specialtyLabel.TabIndex = 4;
            this.specialtyLabel.Text = "Especialidad";
            // 
            // workingDaysLabel
            // 
            this.workingDaysLabel.ForeColor = System.Drawing.Color.DimGray;
            this.workingDaysLabel.Location = new System.Drawing.Point(92, 298);
            this.workingDaysLabel.Name = "workingDaysLabel";
            this.workingDaysLabel.Size = new System.Drawing.Size(190, 28);
            this.workingDaysLabel.TabIndex = 5;
            this.workingDaysLabel.Text = "Días de atención";
            // 
            // showBusyCheck
            // 
            this.showBusyCheck.AutoSize = true;
            this.showBusyCheck.Checked = true;
            this.showBusyCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showBusyCheck.Location = new System.Drawing.Point(12, 344);
            this.showBusyCheck.Name = "showBusyCheck";
            this.showBusyCheck.Size = new System.Drawing.Size(214, 19);
            this.showBusyCheck.TabIndex = 6;
            this.showBusyCheck.Text = "Mostrar ocupados de otras sedes";
            this.showBusyCheck.UseVisualStyleBackColor = true;
            this.showBusyCheck.CheckedChanged += new System.EventHandler(this.showBusyCheck_CheckedChanged);
            // 
            // icsLink
            // 
            this.icsLink.AutoSize = true;
            this.icsLink.LinkColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.icsLink.Location = new System.Drawing.Point(12, 378);
            this.icsLink.Name = "icsLink";
            this.icsLink.Size = new System.Drawing.Size(176, 15);
            this.icsLink.TabIndex = 7;
            this.icsLink.TabStop = true;
            this.icsLink.Text = "Copiar enlace .ics del médico";
            this.icsLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.icsLink_LinkClicked);
            // 
            // readmeLink
            // 
            this.readmeLink.AutoSize = true;
            this.readmeLink.LinkColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.readmeLink.Location = new System.Drawing.Point(12, 404);
            this.readmeLink.Name = "readmeLink";
            this.readmeLink.Size = new System.Drawing.Size(130, 15);
            this.readmeLink.TabIndex = 8;
            this.readmeLink.TabStop = true;
            this.readmeLink.Text = "Abrir manual (README)";
            this.readmeLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.readmeLink_LinkClicked);
            // 
            // centerPanel
            // 
            this.centerPanel.Controls.Add(this.agendaList);
            this.centerPanel.Controls.Add(this.buttonsPanel);
            this.centerPanel.Controls.Add(this.dateLabel);
            this.centerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.centerPanel.Location = new System.Drawing.Point(300, 64);
            this.centerPanel.Name = "centerPanel";
            this.centerPanel.Padding = new System.Windows.Forms.Padding(12);
            this.centerPanel.Size = new System.Drawing.Size(800, 614);
            this.centerPanel.TabIndex = 2;
            // 
            // agendaList
            // 
            this.agendaList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.agendaList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.agendaList.FormattingEnabled = true;
            this.agendaList.IntegralHeight = false;
            this.agendaList.ItemHeight = 34;
            this.agendaList.Location = new System.Drawing.Point(12, 48);
            this.agendaList.Name = "agendaList";
            this.agendaList.Size = new System.Drawing.Size(776, 502);
            this.agendaList.TabIndex = 0;
            this.agendaList.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.agendaList_DrawItem);
            this.agendaList.SelectedIndexChanged += new System.EventHandler(this.agendaList_SelectedIndexChanged);
            this.agendaList.DoubleClick += new System.EventHandler(this.agendaList_DoubleClick);
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Controls.Add(this.refreshButton);
            this.buttonsPanel.Controls.Add(this.cancelAppointmentButton);
            this.buttonsPanel.Controls.Add(this.editButton);
            this.buttonsPanel.Controls.Add(this.newButton);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonsPanel.Location = new System.Drawing.Point(12, 550);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Size = new System.Drawing.Size(776, 52);
            this.buttonsPanel.TabIndex = 1;
            // 
            // newButton
            // 
            this.newButton.BackColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.newButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newButton.ForeColor = System.Drawing.Color.White;
            this.newButton.Location = new System.Drawing.Point(0, 10);
            this.newButton.Name = "newButton";
            this.newButton.Size = new System.Drawing.Size(130, 34);
            this.newButton.TabIndex = 0;
            this.newButton.Text = "Nueva cita";
            this.newButton.UseVisualStyleBackColor = false;
            this.newButton.Click += new System.EventHandler(this.newButton_Click);
            // 
            // editButton
            // 
            this.editButton.Location = new System.Drawing.Point(140, 10);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(130, 34);
            this.editButton.TabIndex = 1;
            this.editButton.Text = "Mover / editar";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // cancelAppointmentButton
            // 
            this.cancelAppointmentButton.Location = new System.Drawing.Point(280, 10);
            this.cancelAppointmentButton.Name = "cancelAppointmentButton";
            this.cancelAppointmentButton.Size = new System.Drawing.Size(130, 34);
            this.cancelAppointmentButton.TabIndex = 2;
            this.cancelAppointmentButton.Text = "Cancelar cita";
            this.cancelAppointmentButton.UseVisualStyleBackColor = true;
            this.cancelAppointmentButton.Click += new System.EventHandler(this.cancelAppointmentButton_Click);
            // 
            // refreshButton
            // 
            this.refreshButton.Location = new System.Drawing.Point(420, 10);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(130, 34);
            this.refreshButton.TabIndex = 3;
            this.refreshButton.Text = "Actualizar";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            // 
            // dateLabel
            // 
            this.dateLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dateLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.dateLabel.Location = new System.Drawing.Point(12, 12);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(776, 36);
            this.dateLabel.TabIndex = 2;
            this.dateLabel.Text = "Fecha";
            this.dateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.realtimeLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 678);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip.TabIndex = 3;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(900, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Sin conexión";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // realtimeLabel
            //
            this.realtimeLabel.Name = "realtimeLabel";
            this.realtimeLabel.Size = new System.Drawing.Size(150, 17);
            this.realtimeLabel.Text = "Tiempo real: conectando…";
            //
            // replicationButton
            //
            this.replicationButton.Location = new System.Drawing.Point(12, 424);
            this.replicationButton.Name = "replicationButton";
            this.replicationButton.Size = new System.Drawing.Size(270, 30);
            this.replicationButton.TabIndex = 9;
            this.replicationButton.Text = "Cola de replicación";
            this.replicationButton.UseVisualStyleBackColor = true;
            this.replicationButton.Click += new System.EventHandler(this.replicationButton_Click);
            //
            // importButton
            //
            this.importButton.Location = new System.Drawing.Point(12, 458);
            this.importButton.Name = "importButton";
            this.importButton.Size = new System.Drawing.Size(270, 30);
            this.importButton.TabIndex = 10;
            this.importButton.Text = "Importar .ics…";
            this.importButton.UseVisualStyleBackColor = true;
            this.importButton.Click += new System.EventHandler(this.importButton_Click);
            //
            // legendTitleLabel
            //
            this.legendTitleLabel.AutoSize = true;
            this.legendTitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.legendTitleLabel.Location = new System.Drawing.Point(12, 498);
            this.legendTitleLabel.Name = "legendTitleLabel";
            this.legendTitleLabel.Size = new System.Drawing.Size(55, 15);
            this.legendTitleLabel.TabIndex = 11;
            this.legendTitleLabel.Text = "Leyenda";
            //
            // legendOwnLabel
            //
            this.legendOwnLabel.AutoSize = true;
            this.legendOwnLabel.ForeColor = System.Drawing.Color.FromArgb(30, 90, 168);
            this.legendOwnLabel.Location = new System.Drawing.Point(12, 516);
            this.legendOwnLabel.Name = "legendOwnLabel";
            this.legendOwnLabel.Size = new System.Drawing.Size(200, 15);
            this.legendOwnLabel.TabIndex = 12;
            this.legendOwnLabel.Text = "▌ Azul / color: cita propia";
            //
            // legendOtherLabel
            //
            this.legendOtherLabel.AutoSize = true;
            this.legendOtherLabel.ForeColor = System.Drawing.Color.Gray;
            this.legendOtherLabel.Location = new System.Drawing.Point(12, 534);
            this.legendOtherLabel.Name = "legendOtherLabel";
            this.legendOtherLabel.Size = new System.Drawing.Size(200, 15);
            this.legendOtherLabel.TabIndex = 13;
            this.legendOtherLabel.Text = "▌ Gris: ocupado en otra sede";
            //
            // legendExternalLabel
            //
            this.legendExternalLabel.AutoSize = true;
            this.legendExternalLabel.ForeColor = System.Drawing.Color.Gray;
            this.legendExternalLabel.Location = new System.Drawing.Point(12, 552);
            this.legendExternalLabel.Name = "legendExternalLabel";
            this.legendExternalLabel.Size = new System.Drawing.Size(200, 15);
            this.legendExternalLabel.TabIndex = 14;
            this.legendExternalLabel.Text = "▨ Gris rayado: agenda externa";
            //
            // legendConflictLabel
            //
            this.legendConflictLabel.AutoSize = true;
            this.legendConflictLabel.ForeColor = System.Drawing.Color.FromArgb(192, 32, 38);
            this.legendConflictLabel.Location = new System.Drawing.Point(12, 570);
            this.legendConflictLabel.Name = "legendConflictLabel";
            this.legendConflictLabel.Size = new System.Drawing.Size(200, 15);
            this.legendConflictLabel.TabIndex = 15;
            this.legendConflictLabel.Text = "▌ Rojo: conflicto";
            // 
            // pollingTimer
            // 
            this.pollingTimer.Tick += new System.EventHandler(this.pollingTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 570);
            this.Controls.Add(this.centerPanel);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AgendaClinic";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.doctorPhoto)).EndInit();
            this.centerPanel.ResumeLayout(false);
            this.buttonsPanel.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label clinicLabel;
        private System.Windows.Forms.ComboBox clinicCombo;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.Label doctorSectionLabel;
        private System.Windows.Forms.ComboBox doctorCombo;
        private System.Windows.Forms.PictureBox doctorPhoto;
        private System.Windows.Forms.Label specialtyLabel;
        private System.Windows.Forms.Label workingDaysLabel;
        private System.Windows.Forms.CheckBox showBusyCheck;
        private System.Windows.Forms.LinkLabel icsLink;
        private System.Windows.Forms.LinkLabel readmeLink;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.ListBox agendaList;
        private System.Windows.Forms.Panel buttonsPanel;
        private System.Windows.Forms.Button newButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button cancelAppointmentButton;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel realtimeLabel;
        private System.Windows.Forms.Button replicationButton;
        private System.Windows.Forms.Button importButton;
        private System.Windows.Forms.Label legendTitleLabel;
        private System.Windows.Forms.Label legendOwnLabel;
        private System.Windows.Forms.Label legendOtherLabel;
        private System.Windows.Forms.Label legendExternalLabel;
        private System.Windows.Forms.Label legendConflictLabel;
        private System.Windows.Forms.Timer pollingTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
