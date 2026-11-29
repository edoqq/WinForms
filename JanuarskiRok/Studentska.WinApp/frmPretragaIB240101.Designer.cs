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
            dataGridView1 = new DataGridView();
            IndeksImePrezime = new DataGridViewTextBoxColumn();
            Knjiga = new DataGridViewTextBoxColumn();
            DatumIznajmljivanja = new DataGridViewTextBoxColumn();
            DatumVracanja = new DataGridViewTextBoxColumn();
            Vracena = new DataGridViewCheckBoxColumn();
            btnVrati = new DataGridViewButtonColumn();
            label1 = new Label();
            txtImeKnjiga = new TextBox();
            cbVracena = new CheckBox();
            btnDodaj = new Button();
            btnIznajmljivanja = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IndeksImePrezime, Knjiga, DatumIznajmljivanja, DatumVracanja, Vracena, btnVrati });
            dataGridView1.Location = new Point(12, 98);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(804, 318);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentDoubleClick += dataGridView1_CellContentDoubleClick;
            // 
            // IndeksImePrezime
            // 
            IndeksImePrezime.DataPropertyName = "IndeksImePrezime";
            IndeksImePrezime.HeaderText = "(Indeks)Ime i Prezime";
            IndeksImePrezime.MinimumWidth = 6;
            IndeksImePrezime.Name = "IndeksImePrezime";
            IndeksImePrezime.ReadOnly = true;
            IndeksImePrezime.Width = 125;
            // 
            // Knjiga
            // 
            Knjiga.DataPropertyName = "Knjiga";
            Knjiga.HeaderText = "Knjiga";
            Knjiga.MinimumWidth = 6;
            Knjiga.Name = "Knjiga";
            Knjiga.ReadOnly = true;
            Knjiga.Width = 125;
            // 
            // DatumIznajmljivanja
            // 
            DatumIznajmljivanja.DataPropertyName = "DatumIznajmljivanja";
            DatumIznajmljivanja.HeaderText = "Datum Iznajmljivanja";
            DatumIznajmljivanja.MinimumWidth = 6;
            DatumIznajmljivanja.Name = "DatumIznajmljivanja";
            DatumIznajmljivanja.ReadOnly = true;
            DatumIznajmljivanja.Width = 125;
            // 
            // DatumVracanja
            // 
            DatumVracanja.DataPropertyName = "DatumVracanja";
            DatumVracanja.HeaderText = "Datum Vracanja";
            DatumVracanja.MinimumWidth = 6;
            DatumVracanja.Name = "DatumVracanja";
            DatumVracanja.ReadOnly = true;
            DatumVracanja.Width = 125;
            // 
            // Vracena
            // 
            Vracena.DataPropertyName = "Vracena";
            Vracena.HeaderText = "Vracena";
            Vracena.MinimumWidth = 6;
            Vracena.Name = "Vracena";
            Vracena.ReadOnly = true;
            Vracena.Width = 125;
            // 
            // btnVrati
            // 
            btnVrati.DataPropertyName = "btnVrati";
            btnVrati.HeaderText = "";
            btnVrati.MinimumWidth = 6;
            btnVrati.Name = "btnVrati";
            btnVrati.ReadOnly = true;
            btnVrati.Text = "Vrati";
            btnVrati.UseColumnTextForButtonValue = true;
            btnVrati.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 22);
            label1.Name = "label1";
            label1.Size = new Size(263, 20);
            label1.TabIndex = 1;
            label1.Text = "Ime i prezime korisnika ili naziv knjige:";
            // 
            // txtImeKnjiga
            // 
            txtImeKnjiga.Location = new Point(22, 45);
            txtImeKnjiga.Name = "txtImeKnjiga";
            txtImeKnjiga.Size = new Size(278, 27);
            txtImeKnjiga.TabIndex = 2;
            txtImeKnjiga.TextChanged += txtImeKnjiga_TextChanged;
            // 
            // cbVracena
            // 
            cbVracena.AutoSize = true;
            cbVracena.Location = new Point(306, 48);
            cbVracena.Name = "cbVracena";
            cbVracena.Size = new Size(83, 24);
            cbVracena.TabIndex = 3;
            cbVracena.Text = "Vracena";
            cbVracena.UseVisualStyleBackColor = true;
            cbVracena.CheckedChanged += cbVracena_CheckedChanged;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(528, 45);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(133, 29);
            btnDodaj.TabIndex = 4;
            btnDodaj.Text = "Dodaj knjigu";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnIznajmljivanja
            // 
            btnIznajmljivanja.Location = new Point(667, 44);
            btnIznajmljivanja.Name = "btnIznajmljivanja";
            btnIznajmljivanja.Size = new Size(121, 29);
            btnIznajmljivanja.TabIndex = 4;
            btnIznajmljivanja.Text = "Iznajmljivanja";
            btnIznajmljivanja.UseVisualStyleBackColor = true;
            btnIznajmljivanja.Click += btnIznajmljivanja_Click;
            // 
            // frmPretragaIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(852, 450);
            Controls.Add(btnIznajmljivanja);
            Controls.Add(btnDodaj);
            Controls.Add(cbVracena);
            Controls.Add(txtImeKnjiga);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "frmPretragaIB240101";
            Text = "frmPretragaIB240101";
            Load += frmPretragaIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txtImeKnjiga;
        private CheckBox cbVracena;
        private Button btnDodaj;
        private Button btnIznajmljivanja;
        private DataGridViewTextBoxColumn IndeksImePrezime;
        private DataGridViewTextBoxColumn Knjiga;
        private DataGridViewTextBoxColumn DatumIznajmljivanja;
        private DataGridViewTextBoxColumn DatumVracanja;
        private DataGridViewCheckBoxColumn Vracena;
        private DataGridViewButtonColumn btnVrati;
    }
}