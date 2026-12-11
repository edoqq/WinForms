namespace Studentska.WinApp
{
    partial class frmPretragaIB240101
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
            txtStudentSekcija = new TextBox();
            cmbNacin = new ComboBox();
            label1 = new Label();
            btnNovaSekcija = new Button();
            dataGridView1 = new DataGridView();
            Student = new DataGridViewTextBoxColumn();
            Sekcija = new DataGridViewTextBoxColumn();
            Period = new DataGridViewTextBoxColumn();
            IznosUplate = new DataGridViewTextBoxColumn();
            NacinPlacanja = new DataGridViewTextBoxColumn();
            DatumUplate = new DataGridViewTextBoxColumn();
            btnObrisi = new DataGridViewButtonColumn();
            btnNovaUplata = new Button();
            label2 = new Label();
            btnPrint = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtStudentSekcija
            // 
            txtStudentSekcija.Location = new Point(12, 30);
            txtStudentSekcija.Name = "txtStudentSekcija";
            txtStudentSekcija.Size = new Size(356, 23);
            txtStudentSekcija.TabIndex = 0;
            txtStudentSekcija.TextChanged += txtStudentSekcija_TextChanged;
            // 
            // cmbNacin
            // 
            cmbNacin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNacin.FormattingEnabled = true;
            cmbNacin.Items.AddRange(new object[] { "Sve", "GOTOVINA", "KARTICA", "ONLINE" });
            cmbNacin.Location = new Point(384, 31);
            cmbNacin.Name = "cmbNacin";
            cmbNacin.Size = new Size(194, 23);
            cmbNacin.TabIndex = 1;
            cmbNacin.SelectedIndexChanged += cmbNacin_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(207, 15);
            label1.TabIndex = 2;
            label1.Text = "Ime i prezime studenta ili naziv sekcije";
            // 
            // btnNovaSekcija
            // 
            btnNovaSekcija.Location = new Point(584, 25);
            btnNovaSekcija.Name = "btnNovaSekcija";
            btnNovaSekcija.Size = new Size(99, 31);
            btnNovaSekcija.TabIndex = 3;
            btnNovaSekcija.Text = "Nova Sekcija";
            btnNovaSekcija.UseVisualStyleBackColor = true;
            btnNovaSekcija.Click += btnNovaSekcija_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Student, Sekcija, Period, IznosUplate, NacinPlacanja, DatumUplate, btnObrisi });
            dataGridView1.Location = new Point(12, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(776, 326);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentDoubleClick += dataGridView1_CellContentDoubleClick;
            // 
            // Student
            // 
            Student.DataPropertyName = "Student";
            Student.HeaderText = "Student";
            Student.Name = "Student";
            Student.ReadOnly = true;
            // 
            // Sekcija
            // 
            Sekcija.DataPropertyName = "Sekcija";
            Sekcija.HeaderText = "Sekcija";
            Sekcija.Name = "Sekcija";
            Sekcija.ReadOnly = true;
            // 
            // Period
            // 
            Period.DataPropertyName = "Period";
            Period.HeaderText = "Period";
            Period.Name = "Period";
            Period.ReadOnly = true;
            // 
            // IznosUplate
            // 
            IznosUplate.DataPropertyName = "IznosUplate";
            IznosUplate.HeaderText = "Iznos(BAM)";
            IznosUplate.Name = "IznosUplate";
            IznosUplate.ReadOnly = true;
            // 
            // NacinPlacanja
            // 
            NacinPlacanja.DataPropertyName = "NacinPlacanja";
            NacinPlacanja.HeaderText = "Nacin placanja";
            NacinPlacanja.Name = "NacinPlacanja";
            NacinPlacanja.ReadOnly = true;
            // 
            // DatumUplate
            // 
            DatumUplate.DataPropertyName = "DatumUplate";
            DatumUplate.HeaderText = "DatumUplate";
            DatumUplate.Name = "DatumUplate";
            DatumUplate.ReadOnly = true;
            // 
            // btnObrisi
            // 
            btnObrisi.DataPropertyName = "btnObrisi";
            btnObrisi.HeaderText = "";
            btnObrisi.Name = "btnObrisi";
            btnObrisi.ReadOnly = true;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseColumnTextForButtonValue = true;
            // 
            // btnNovaUplata
            // 
            btnNovaUplata.Location = new Point(689, 24);
            btnNovaUplata.Name = "btnNovaUplata";
            btnNovaUplata.Size = new Size(99, 33);
            btnNovaUplata.TabIndex = 3;
            btnNovaUplata.Text = "Nova Uplata";
            btnNovaUplata.UseVisualStyleBackColor = true;
            btnNovaUplata.Click += btnNovaUplata_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(384, 9);
            label2.Name = "label2";
            label2.Size = new Size(85, 15);
            label2.TabIndex = 2;
            label2.Text = "Nacin placanja";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(689, 415);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(99, 23);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // frmPretragaIB240101
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(btnPrint);
            Controls.Add(btnNovaUplata);
            Controls.Add(btnNovaSekcija);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbNacin);
            Controls.Add(txtStudentSekcija);
            Name = "frmPretragaIB240101";
            Text = "frmPretragaIB240101";
            Load += frmPretragaIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentSekcija;
        private ComboBox cmbNacin;
        private Label label1;
        private Button btnNovaSekcija;
        private DataGridView dataGridView1;
        private Button btnNovaUplata;
        private Label label2;
        private Button btnPrint;
        private DataGridViewTextBoxColumn Student;
        private DataGridViewTextBoxColumn Sekcija;
        private DataGridViewTextBoxColumn Period;
        private DataGridViewTextBoxColumn IznosUplate;
        private DataGridViewTextBoxColumn NacinPlacanja;
        private DataGridViewTextBoxColumn DatumUplate;
        private DataGridViewButtonColumn btnObrisi;
    }
}