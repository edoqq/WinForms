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
            label1 = new Label();
            btnNoviProjekt = new Button();
            dataGridView1 = new DataGridView();
            Student = new DataGridViewTextBoxColumn();
            Projekt = new DataGridViewTextBoxColumn();
            RokZavrsetka = new DataGridViewTextBoxColumn();
            StatusPrijave = new DataGridViewTextBoxColumn();
            DatumPrijave = new DataGridViewTextBoxColumn();
            DatumPromjeneStatusa = new DataGridViewTextBoxColumn();
            StanjePrijave = new DataGridViewTextBoxColumn();
            btnArhiviraj = new DataGridViewButtonColumn();
            cmbStatus = new ComboBox();
            textBox1 = new TextBox();
            cmbStanje = new ComboBox();
            btnNovaPrijava = new Button();
            label2 = new Label();
            label3 = new Label();
            btnPrint = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 9);
            label1.Name = "label1";
            label1.Size = new Size(274, 20);
            label1.TabIndex = 0;
            label1.Text = "Ime i prezime studenta ili naziv projekta";
            // 
            // btnNoviProjekt
            // 
            btnNoviProjekt.Location = new Point(789, 32);
            btnNoviProjekt.Name = "btnNoviProjekt";
            btnNoviProjekt.Size = new Size(107, 29);
            btnNoviProjekt.TabIndex = 1;
            btnNoviProjekt.Text = "Novi Projekt";
            btnNoviProjekt.UseVisualStyleBackColor = true;
            btnNoviProjekt.Click += btnNoviProjekt_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Student, Projekt, RokZavrsetka, StatusPrijave, DatumPrijave, DatumPromjeneStatusa, StanjePrijave, btnArhiviraj });
            dataGridView1.Location = new Point(12, 80);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1023, 307);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentDoubleClick += dataGridView1_CellContentDoubleClick;
            // 
            // Student
            // 
            Student.DataPropertyName = "Student";
            Student.HeaderText = "Student";
            Student.MinimumWidth = 6;
            Student.Name = "Student";
            Student.ReadOnly = true;
            Student.Width = 125;
            // 
            // Projekt
            // 
            Projekt.DataPropertyName = "Projekt";
            Projekt.HeaderText = "Projekt";
            Projekt.MinimumWidth = 6;
            Projekt.Name = "Projekt";
            Projekt.ReadOnly = true;
            Projekt.Width = 125;
            // 
            // RokZavrsetka
            // 
            RokZavrsetka.DataPropertyName = "RokZavrsetka";
            RokZavrsetka.HeaderText = "Rok Zavrsetka";
            RokZavrsetka.MinimumWidth = 6;
            RokZavrsetka.Name = "RokZavrsetka";
            RokZavrsetka.Width = 125;
            // 
            // StatusPrijave
            // 
            StatusPrijave.DataPropertyName = "StatusPrijave";
            StatusPrijave.HeaderText = "Status Prijave";
            StatusPrijave.MinimumWidth = 6;
            StatusPrijave.Name = "StatusPrijave";
            StatusPrijave.ReadOnly = true;
            StatusPrijave.Width = 125;
            // 
            // DatumPrijave
            // 
            DatumPrijave.DataPropertyName = "DatumPrijave";
            DatumPrijave.HeaderText = "Prijavljen";
            DatumPrijave.MinimumWidth = 6;
            DatumPrijave.Name = "DatumPrijave";
            DatumPrijave.ReadOnly = true;
            DatumPrijave.Width = 125;
            // 
            // DatumPromjeneStatusa
            // 
            DatumPromjeneStatusa.DataPropertyName = "DatumPromjeneStatusa";
            DatumPromjeneStatusa.HeaderText = "Promjena";
            DatumPromjeneStatusa.MinimumWidth = 6;
            DatumPromjeneStatusa.Name = "DatumPromjeneStatusa";
            DatumPromjeneStatusa.ReadOnly = true;
            DatumPromjeneStatusa.Width = 125;
            // 
            // StanjePrijave
            // 
            StanjePrijave.DataPropertyName = "StanjePrijave";
            StanjePrijave.HeaderText = "StanjePrijave";
            StanjePrijave.MinimumWidth = 6;
            StanjePrijave.Name = "StanjePrijave";
            StanjePrijave.ReadOnly = true;
            StanjePrijave.Width = 125;
            // 
            // btnArhiviraj
            // 
            btnArhiviraj.DataPropertyName = "btnArhiviraj";
            btnArhiviraj.HeaderText = "";
            btnArhiviraj.MinimumWidth = 6;
            btnArhiviraj.Name = "btnArhiviraj";
            btnArhiviraj.Text = "Arhiviraj";
            btnArhiviraj.UseColumnTextForButtonValue = true;
            btnArhiviraj.Width = 125;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Sve", "PODNESENA", "PRIHVACENA", "ODBIJENA", "ZAVRSENA" });
            cmbStatus.Location = new Point(380, 32);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(207, 28);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(21, 32);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(356, 27);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // cmbStanje
            // 
            cmbStanje.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStanje.FormattingEnabled = true;
            cmbStanje.Items.AddRange(new object[] { "Sve", "Aktivna", "Arhivirana" });
            cmbStanje.Location = new Point(593, 32);
            cmbStanje.Name = "cmbStanje";
            cmbStanje.Size = new Size(190, 28);
            cmbStanje.TabIndex = 3;
            cmbStanje.SelectedIndexChanged += cmbStanje_SelectedIndexChanged;
            // 
            // btnNovaPrijava
            // 
            btnNovaPrijava.Location = new Point(902, 31);
            btnNovaPrijava.Name = "btnNovaPrijava";
            btnNovaPrijava.Size = new Size(104, 29);
            btnNovaPrijava.TabIndex = 1;
            btnNovaPrijava.Text = "Nova Prijava";
            btnNovaPrijava.UseVisualStyleBackColor = true;
            btnNovaPrijava.Click += btnNovaPrijava_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(380, 9);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 0;
            label2.Text = "Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(593, 9);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 0;
            label3.Text = "Stanje";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(941, 420);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(94, 29);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // frmPretragaIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1047, 461);
            Controls.Add(textBox1);
            Controls.Add(cmbStanje);
            Controls.Add(cmbStatus);
            Controls.Add(dataGridView1);
            Controls.Add(btnPrint);
            Controls.Add(btnNovaPrijava);
            Controls.Add(btnNoviProjekt);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmPretragaIB240101";
            Text = "frmPretragaIB240101";
            Load += frmPretragaIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnNoviProjekt;
        private DataGridView dataGridView1;
        private ComboBox cmbStatus;
        private TextBox textBox1;
        private ComboBox cmbStanje;
        private Button btnNovaPrijava;
        private Label label2;
        private Label label3;
        private Button btnPrint;
        private DataGridViewTextBoxColumn Student;
        private DataGridViewTextBoxColumn Projekt;
        private DataGridViewTextBoxColumn RokZavrsetka;
        private DataGridViewTextBoxColumn StatusPrijave;
        private DataGridViewTextBoxColumn DatumPrijave;
        private DataGridViewTextBoxColumn DatumPromjeneStatusa;
        private DataGridViewTextBoxColumn StanjePrijave;
        private DataGridViewButtonColumn btnArhiviraj;
    }
}