namespace Studentska.WinApp
{
    partial class frmPraksaAddEdit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbStudent = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            label1 = new Label();
            groupBox1 = new GroupBox();
            gbtxtInfo = new TextBox();
            btnGenerisi = new Button();
            cmbKompanija = new ComboBox();
            label2 = new Label();
            cmbStatus = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            btnSacuvaj = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbStudent
            // 
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(12, 24);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(322, 28);
            cmbStudent.TabIndex = 0;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(12, 110);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(322, 27);
            dateTimePicker1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 1);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 2;
            label1.Text = "Student";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(gbtxtInfo);
            groupBox1.Controls.Add(btnGenerisi);
            groupBox1.Location = new Point(12, 191);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(737, 247);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // gbtxtInfo
            // 
            gbtxtInfo.Location = new Point(6, 61);
            gbtxtInfo.Multiline = true;
            gbtxtInfo.Name = "gbtxtInfo";
            gbtxtInfo.Size = new Size(725, 180);
            gbtxtInfo.TabIndex = 5;
            // 
            // btnGenerisi
            // 
            btnGenerisi.Location = new Point(23, 26);
            btnGenerisi.Name = "btnGenerisi";
            btnGenerisi.Size = new Size(708, 29);
            btnGenerisi.TabIndex = 4;
            btnGenerisi.Text = "Generisi Zahtjeve";
            btnGenerisi.UseVisualStyleBackColor = true;
            btnGenerisi.Click += btnGenerisi_Click;
            // 
            // cmbKompanija
            // 
            cmbKompanija.FormattingEnabled = true;
            cmbKompanija.Location = new Point(362, 24);
            cmbKompanija.Name = "cmbKompanija";
            cmbKompanija.Size = new Size(292, 28);
            cmbKompanija.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(362, 1);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 2;
            label2.Text = "Kompanija";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "PODNESENA", "PRIHVACENA", "ODBIJENA", "REALIZOVANA" });
            cmbStatus.Location = new Point(362, 112);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(292, 28);
            cmbStatus.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(362, 89);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 2;
            label3.Text = "Status Prijave:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 89);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 2;
            label4.Text = "Datum prijave";
            label4.Click += label3_Click;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(562, 156);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(196, 29);
            btnSacuvaj.TabIndex = 4;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // frmPraksaAddEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(btnSacuvaj);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmbStatus);
            Controls.Add(cmbKompanija);
            Controls.Add(cmbStudent);
            Name = "frmPraksaAddEdit";
            Text = "frmPraksaAddEdit";
            Load += frmPraksaAddEdit_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbStudent;
        private DateTimePicker dateTimePicker1;
        private Label label1;
        private GroupBox groupBox1;
        private Button btnGenerisi;
        private ComboBox cmbKompanija;
        private Label label2;
        private ComboBox cmbStatus;
        private Label label3;
        private TextBox gbtxtInfo;
        private Label label4;
        private Button btnSacuvaj;
    }
}