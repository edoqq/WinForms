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
            dataGridView1 = new DataGridView();
            Student = new DataGridViewTextBoxColumn();
            Kompanija = new DataGridViewTextBoxColumn();
            Grad = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            DatumPromjeneStatusa = new DataGridViewTextBoxColumn();
            btnObrisi = new DataGridViewButtonColumn();
            cmbStatus = new ComboBox();
            txtImePrzimeKompanija = new TextBox();
            btnNova = new Button();
            label2 = new Label();
            btnPraksa = new Button();
            btnPotvrda = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(292, 20);
            label1.TabIndex = 0;
            label1.Text = "Ime i prezime studenta ili naziv kompanije:";
            label1.Click += label1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Student, Kompanija, Grad, Status, DatumPromjeneStatusa, btnObrisi });
            dataGridView1.Location = new Point(12, 88);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(847, 287);
            dataGridView1.TabIndex = 1;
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
            // Kompanija
            // 
            Kompanija.DataPropertyName = "Kompanija";
            Kompanija.HeaderText = "Kompanija";
            Kompanija.MinimumWidth = 6;
            Kompanija.Name = "Kompanija";
            Kompanija.ReadOnly = true;
            Kompanija.Width = 125;
            // 
            // Grad
            // 
            Grad.DataPropertyName = "Grad";
            Grad.HeaderText = "Grad";
            Grad.MinimumWidth = 6;
            Grad.Name = "Grad";
            Grad.ReadOnly = true;
            Grad.Width = 125;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.HeaderText = "Status Zahtjeva";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            Status.Width = 125;
            // 
            // DatumPromjeneStatusa
            // 
            DatumPromjeneStatusa.DataPropertyName = "DatumPromjeneStatusa";
            DatumPromjeneStatusa.HeaderText = "Datum Promjene";
            DatumPromjeneStatusa.MinimumWidth = 6;
            DatumPromjeneStatusa.Name = "DatumPromjeneStatusa";
            DatumPromjeneStatusa.ReadOnly = true;
            DatumPromjeneStatusa.Width = 125;
            // 
            // btnObrisi
            // 
            btnObrisi.HeaderText = "";
            btnObrisi.MinimumWidth = 6;
            btnObrisi.Name = "btnObrisi";
            btnObrisi.ReadOnly = true;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseColumnTextForButtonValue = true;
            btnObrisi.Width = 125;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "PODNESENA", "PRIHVACENA", "ODBIJENA", "REALIZOVANA" });
            cmbStatus.Location = new Point(420, 40);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // txtImePrzimeKompanija
            // 
            txtImePrzimeKompanija.Location = new Point(12, 40);
            txtImePrzimeKompanija.Name = "txtImePrzimeKompanija";
            txtImePrzimeKompanija.Size = new Size(402, 27);
            txtImePrzimeKompanija.TabIndex = 5;
            txtImePrzimeKompanija.TextChanged += txtImePrzimeKompanija_TextChanged;
            // 
            // btnNova
            // 
            btnNova.Location = new Point(577, 38);
            btnNova.Name = "btnNova";
            btnNova.Size = new Size(138, 29);
            btnNova.TabIndex = 6;
            btnNova.Text = "Nova kompanija";
            btnNova.UseVisualStyleBackColor = true;
            btnNova.Click += btnNova_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(420, 9);
            label2.Name = "label2";
            label2.Size = new Size(108, 20);
            label2.TabIndex = 0;
            label2.Text = "Status zahtjeva";
            // 
            // btnPraksa
            // 
            btnPraksa.Location = new Point(721, 39);
            btnPraksa.Name = "btnPraksa";
            btnPraksa.Size = new Size(138, 29);
            btnPraksa.TabIndex = 6;
            btnPraksa.Text = "Nova praksa";
            btnPraksa.UseVisualStyleBackColor = true;
            btnPraksa.Click += btnPraksa_Click;
            // 
            // btnPotvrda
            // 
            btnPotvrda.Location = new Point(765, 381);
            btnPotvrda.Name = "btnPotvrda";
            btnPotvrda.Size = new Size(94, 29);
            btnPotvrda.TabIndex = 6;
            btnPotvrda.Text = "Print";
            btnPotvrda.UseVisualStyleBackColor = true;
            btnPotvrda.Click += btnPotvrda_Click;
            // 
            // frmPretragaIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(871, 450);
            Controls.Add(btnPotvrda);
            Controls.Add(btnPraksa);
            Controls.Add(btnNova);
            Controls.Add(txtImePrzimeKompanija);
            Controls.Add(cmbStatus);
            Controls.Add(dataGridView1);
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
        private DataGridView dataGridView1;
        private ComboBox cmbStatus;
        private TextBox txtImePrzimeKompanija;
        private Button btnNova;
        private Label label2;
        private Button btnPraksa;
        private Button btnPotvrda;
        private DataGridViewTextBoxColumn Student;
        private DataGridViewTextBoxColumn Kompanija;
        private DataGridViewTextBoxColumn Grad;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn DatumPromjeneStatusa;
        private DataGridViewButtonColumn btnObrisi;
    }
}