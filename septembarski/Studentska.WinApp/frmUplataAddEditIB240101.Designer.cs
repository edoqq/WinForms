namespace Studentska.WinApp
{
    partial class frmUplataAddEditIB240101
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
            label1 = new Label();
            cmbStudent = new ComboBox();
            nupGodina = new NumericUpDown();
            txtGenerisanje = new TextBox();
            btnGenerisi = new Button();
            groupBox1 = new GroupBox();
            btnSacuvaj = new Button();
            txtIznos = new TextBox();
            label2 = new Label();
            cmbSekcija = new ComboBox();
            label3 = new Label();
            cmbNacinPlacanja = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            cmbMjesec = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)nupGodina).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 9);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Student";
            // 
            // cmbStudent
            // 
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(18, 27);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(242, 23);
            cmbStudent.TabIndex = 1;
            // 
            // nupGodina
            // 
            nupGodina.Location = new Point(402, 108);
            nupGodina.Name = "nupGodina";
            nupGodina.Size = new Size(80, 23);
            nupGodina.TabIndex = 2;
            // 
            // txtGenerisanje
            // 
            txtGenerisanje.Location = new Point(6, 63);
            txtGenerisanje.Multiline = true;
            txtGenerisanje.Name = "txtGenerisanje";
            txtGenerisanje.Size = new Size(764, 137);
            txtGenerisanje.TabIndex = 3;
            // 
            // btnGenerisi
            // 
            btnGenerisi.Location = new Point(6, 22);
            btnGenerisi.Name = "btnGenerisi";
            btnGenerisi.Size = new Size(764, 35);
            btnGenerisi.TabIndex = 4;
            btnGenerisi.Text = "Generisi uplate";
            btnGenerisi.UseVisualStyleBackColor = true;
            btnGenerisi.Click += btnGenerisi_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnGenerisi);
            groupBox1.Controls.Add(txtGenerisanje);
            groupBox1.Location = new Point(12, 232);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 206);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Generator info";
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(490, 156);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(100, 45);
            btnSacuvaj.TabIndex = 4;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // txtIznos
            // 
            txtIznos.Location = new Point(505, 107);
            txtIznos.Name = "txtIznos";
            txtIznos.Size = new Size(85, 23);
            txtIznos.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(311, 9);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 0;
            label2.Text = "Sekcija";
            // 
            // cmbSekcija
            // 
            cmbSekcija.FormattingEnabled = true;
            cmbSekcija.Location = new Point(311, 27);
            cmbSekcija.Name = "cmbSekcija";
            cmbSekcija.Size = new Size(242, 23);
            cmbSekcija.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 156);
            label3.Name = "label3";
            label3.Size = new Size(85, 15);
            label3.TabIndex = 0;
            label3.Text = "Nacin placanja";
            // 
            // cmbNacinPlacanja
            // 
            cmbNacinPlacanja.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNacinPlacanja.FormattingEnabled = true;
            cmbNacinPlacanja.Items.AddRange(new object[] { "GOTOVINA", "KARTICA", "ONLINE" });
            cmbNacinPlacanja.Location = new Point(18, 174);
            cmbNacinPlacanja.Name = "cmbNacinPlacanja";
            cmbNacinPlacanja.Size = new Size(242, 23);
            cmbNacinPlacanja.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(18, 107);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(242, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 87);
            label4.Name = "label4";
            label4.Size = new Size(79, 15);
            label4.TabIndex = 0;
            label4.Text = "Datum uplate";
            // 
            // cmbMjesec
            // 
            cmbMjesec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMjesec.FormattingEnabled = true;
            cmbMjesec.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            cmbMjesec.Location = new Point(311, 107);
            cmbMjesec.Name = "cmbMjesec";
            cmbMjesec.Size = new Size(73, 23);
            cmbMjesec.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(311, 87);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 0;
            label5.Text = "Mjesec";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(402, 87);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 0;
            label6.Text = "Godina";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(505, 87);
            label7.Name = "label7";
            label7.Size = new Size(68, 15);
            label7.TabIndex = 0;
            label7.Text = "Iznos(BAM)";
            label7.Click += label6_Click;
            // 
            // frmUplataAddEditIB240101
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnSacuvaj);
            Controls.Add(txtIznos);
            Controls.Add(groupBox1);
            Controls.Add(nupGodina);
            Controls.Add(cmbNacinPlacanja);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cmbMjesec);
            Controls.Add(cmbSekcija);
            Controls.Add(label2);
            Controls.Add(cmbStudent);
            Controls.Add(label1);
            Name = "frmUplataAddEditIB240101";
            Text = "frmUplataAddEditIB240101";
            Load += frmUplataAddEditIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)nupGodina).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbStudent;
        private NumericUpDown nupGodina;
        private TextBox txtGenerisanje;
        private Button btnGenerisi;
        private GroupBox groupBox1;
        private Button btnSacuvaj;
        private TextBox txtIznos;
        private Label label2;
        private ComboBox cmbSekcija;
        private Label label3;
        private ComboBox cmbNacinPlacanja;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private ComboBox cmbMjesec;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}