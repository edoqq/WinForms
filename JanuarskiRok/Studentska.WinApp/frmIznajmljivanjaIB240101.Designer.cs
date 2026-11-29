namespace Studentska.WinApp
{
    partial class frmIznajmljivanjaIB240101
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
            dataGridView1 = new DataGridView();
            IndeksImePrezime = new DataGridViewTextBoxColumn();
            Knjiga = new DataGridViewTextBoxColumn();
            DatumIznajmljivanja = new DataGridViewTextBoxColumn();
            Vracena = new DataGridViewCheckBoxColumn();
            btnIznajmi = new Button();
            label1 = new Label();
            gbIznajmljivanja = new GroupBox();
            gbtextBox1 = new TextBox();
            cmbStudent = new ComboBox();
            label2 = new Label();
            cmbKnjiga = new ComboBox();
            btnGenerisi = new Button();
            btnPotvrda = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            gbIznajmljivanja.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IndeksImePrezime, Knjiga, DatumIznajmljivanja, Vracena });
            dataGridView1.Location = new Point(12, 102);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(799, 232);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // IndeksImePrezime
            // 
            IndeksImePrezime.DataPropertyName = "IndeksImePrezime";
            IndeksImePrezime.Frozen = true;
            IndeksImePrezime.HeaderText = "(Indeks)Ime i prezime";
            IndeksImePrezime.MinimumWidth = 6;
            IndeksImePrezime.Name = "IndeksImePrezime";
            IndeksImePrezime.Width = 125;
            // 
            // Knjiga
            // 
            Knjiga.DataPropertyName = "Knjiga";
            Knjiga.Frozen = true;
            Knjiga.HeaderText = "Knjiga";
            Knjiga.MinimumWidth = 6;
            Knjiga.Name = "Knjiga";
            Knjiga.Width = 125;
            // 
            // DatumIznajmljivanja
            // 
            DatumIznajmljivanja.DataPropertyName = "DatumIznajmljivanja";
            DatumIznajmljivanja.Frozen = true;
            DatumIznajmljivanja.HeaderText = "DatumIznajmljivanja";
            DatumIznajmljivanja.MinimumWidth = 6;
            DatumIznajmljivanja.Name = "DatumIznajmljivanja";
            DatumIznajmljivanja.Width = 125;
            // 
            // Vracena
            // 
            Vracena.DataPropertyName = "Vracena";
            Vracena.Frozen = true;
            Vracena.HeaderText = "Vracena";
            Vracena.MinimumWidth = 6;
            Vracena.Name = "Vracena";
            Vracena.Width = 125;
            // 
            // btnIznajmi
            // 
            btnIznajmi.Location = new Point(699, 34);
            btnIznajmi.Name = "btnIznajmi";
            btnIznajmi.Size = new Size(94, 29);
            btnIznajmi.TabIndex = 1;
            btnIznajmi.Text = "Iznajmi";
            btnIznajmi.UseVisualStyleBackColor = true;
            btnIznajmi.Click += btnIznajmi_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 2;
            label1.Text = "Student";
            // 
            // gbIznajmljivanja
            // 
            gbIznajmljivanja.Controls.Add(gbtextBox1);
            gbIznajmljivanja.Location = new Point(12, 373);
            gbIznajmljivanja.Name = "gbIznajmljivanja";
            gbIznajmljivanja.Size = new Size(781, 184);
            gbIznajmljivanja.TabIndex = 3;
            gbIznajmljivanja.TabStop = false;
            gbIznajmljivanja.Text = "Generator Info";
            // 
            // gbtextBox1
            // 
            gbtextBox1.Location = new Point(6, 26);
            gbtextBox1.Multiline = true;
            gbtextBox1.Name = "gbtextBox1";
            gbtextBox1.Size = new Size(769, 152);
            gbtextBox1.TabIndex = 5;
            // 
            // cmbStudent
            // 
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(12, 34);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(334, 28);
            cmbStudent.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(352, 11);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 2;
            label2.Text = "Knjiga";
            // 
            // cmbKnjiga
            // 
            cmbKnjiga.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKnjiga.FormattingEnabled = true;
            cmbKnjiga.Location = new Point(352, 34);
            cmbKnjiga.Name = "cmbKnjiga";
            cmbKnjiga.Size = new Size(314, 28);
            cmbKnjiga.TabIndex = 4;
            // 
            // btnGenerisi
            // 
            btnGenerisi.Location = new Point(12, 338);
            btnGenerisi.Name = "btnGenerisi";
            btnGenerisi.Size = new Size(239, 29);
            btnGenerisi.TabIndex = 1;
            btnGenerisi.Text = "Generisi Iznajmljivanja";
            btnGenerisi.UseVisualStyleBackColor = true;
            btnGenerisi.Click += btnGenerisi_Click;
            // 
            // btnPotvrda
            // 
            btnPotvrda.Location = new Point(699, 340);
            btnPotvrda.Name = "btnPotvrda";
            btnPotvrda.Size = new Size(94, 29);
            btnPotvrda.TabIndex = 1;
            btnPotvrda.Text = "Potvrda";
            btnPotvrda.UseVisualStyleBackColor = true;
            btnPotvrda.Click += btnPotvrda_Click;
            // 
            // frmIznajmljivanjaIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 571);
            Controls.Add(cmbKnjiga);
            Controls.Add(cmbStudent);
            Controls.Add(label2);
            Controls.Add(gbIznajmljivanja);
            Controls.Add(label1);
            Controls.Add(btnGenerisi);
            Controls.Add(btnPotvrda);
            Controls.Add(btnIznajmi);
            Controls.Add(dataGridView1);
            Name = "frmIznajmljivanjaIB240101";
            Text = "frmIznajmljivanjaIB240101";
            Load += frmIznajmljivanjaIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            gbIznajmljivanja.ResumeLayout(false);
            gbIznajmljivanja.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnIznajmi;
        private Label label1;
        private GroupBox gbIznajmljivanja;
        private TextBox gbtextBox1;
        private ComboBox cmbStudent;
        private Label label2;
        private ComboBox cmbKnjiga;
        private Button btnGenerisi;
        private Button btnPotvrda;
        private DataGridViewTextBoxColumn IndeksImePrezime;
        private DataGridViewTextBoxColumn Knjiga;
        private DataGridViewTextBoxColumn DatumIznajmljivanja;
        private DataGridViewCheckBoxColumn Vracena;
    }
}