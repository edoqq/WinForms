namespace Studentska.WinApp
{
    partial class frmSekcijaAddIB240101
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
            pictureBox1 = new PictureBox();
            txtNaziv = new TextBox();
            label1 = new Label();
            btnSacuvaj = new Button();
            cbAktivna = new CheckBox();
            txtNapomena = new TextBox();
            label2 = new Label();
            txtClanarina = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(23, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(320, 417);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.DoubleClick += pictureBox1_DoubleClick;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(375, 50);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(278, 23);
            txtNaziv.TabIndex = 1;
            txtNaziv.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(375, 32);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 2;
            label1.Text = "Naziv";
            label1.Click += label1_Click_1;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(683, 279);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(75, 23);
            btnSacuvaj.TabIndex = 3;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // cbAktivna
            // 
            cbAktivna.AutoSize = true;
            cbAktivna.Location = new Point(552, 282);
            cbAktivna.Name = "cbAktivna";
            cbAktivna.Size = new Size(66, 19);
            cbAktivna.TabIndex = 4;
            cbAktivna.Text = "Aktivna";
            cbAktivna.UseVisualStyleBackColor = true;
            // 
            // txtNapomena
            // 
            txtNapomena.Location = new Point(375, 109);
            txtNapomena.Multiline = true;
            txtNapomena.Name = "txtNapomena";
            txtNapomena.Size = new Size(278, 136);
            txtNapomena.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(375, 91);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 2;
            label2.Text = "Napomena";
            label2.Click += label1_Click_1;
            // 
            // txtClanarina
            // 
            txtClanarina.Location = new Point(375, 280);
            txtClanarina.Name = "txtClanarina";
            txtClanarina.Size = new Size(151, 23);
            txtClanarina.TabIndex = 1;
            txtClanarina.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(375, 262);
            label3.Name = "label3";
            label3.Size = new Size(142, 15);
            label3.TabIndex = 2;
            label3.Text = "Mjesecna clanarina(BAM)";
            label3.Click += label1_Click_1;
            // 
            // frmSekcijaAddIB240101
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(765, 450);
            Controls.Add(cbAktivna);
            Controls.Add(btnSacuvaj);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNapomena);
            Controls.Add(txtClanarina);
            Controls.Add(txtNaziv);
            Controls.Add(pictureBox1);
            Name = "frmSekcijaAddIB240101";
            Text = "frmSekcijaAddIB240101";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox txtNaziv;
        private Label label1;
        private Button btnSacuvaj;
        private CheckBox cbAktivna;
        private TextBox txtNapomena;
        private Label label2;
        private TextBox txtClanarina;
        private Label label3;
    }
}