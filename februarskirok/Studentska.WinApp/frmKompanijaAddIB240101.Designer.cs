namespace Studentska.WinApp
{
    partial class frmKompanijaAddIB240101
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
            checkBox1 = new CheckBox();
            label1 = new Label();
            cmbGrad = new ComboBox();
            txtNaziv = new TextBox();
            label2 = new Label();
            txtAdresa = new TextBox();
            txtUrl = new TextBox();
            txtBrojStudenata = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(21, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(241, 192);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(553, 166);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(80, 24);
            checkBox1.TabIndex = 1;
            checkBox1.Text = "Aktivna";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(296, 23);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 2;
            label1.Text = "Naziv";
            // 
            // cmbGrad
            // 
            cmbGrad.FormattingEnabled = true;
            cmbGrad.Location = new Point(553, 50);
            cmbGrad.Name = "cmbGrad";
            cmbGrad.Size = new Size(235, 28);
            cmbGrad.TabIndex = 3;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(296, 51);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(251, 27);
            txtNaziv.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(553, 23);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 2;
            label2.Text = "Grad";
            // 
            // txtAdresa
            // 
            txtAdresa.Location = new Point(296, 113);
            txtAdresa.Name = "txtAdresa";
            txtAdresa.Size = new Size(251, 27);
            txtAdresa.TabIndex = 5;
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(553, 113);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(251, 27);
            txtUrl.TabIndex = 5;
            // 
            // txtBrojStudenata
            // 
            txtBrojStudenata.Location = new Point(296, 163);
            txtBrojStudenata.Name = "txtBrojStudenata";
            txtBrojStudenata.Size = new Size(251, 27);
            txtBrojStudenata.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(296, 90);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 2;
            label3.Text = "Adresa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(296, 143);
            label4.Name = "label4";
            label4.Size = new Size(161, 20);
            label4.TabIndex = 2;
            label4.Text = "Maksimalno studenata:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(553, 90);
            label5.Name = "label5";
            label5.Size = new Size(35, 20);
            label5.TabIndex = 2;
            label5.Text = "URL";
            // 
            // button2
            // 
            button2.Location = new Point(694, 161);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 7;
            button2.Text = "Sacuvaj";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // frmKompanijaAddIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 243);
            Controls.Add(button2);
            Controls.Add(txtUrl);
            Controls.Add(txtBrojStudenata);
            Controls.Add(txtAdresa);
            Controls.Add(txtNaziv);
            Controls.Add(cmbGrad);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(pictureBox1);
            Name = "frmKompanijaAddIB240101";
            Text = "frmKompanijaAddIB240101";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private CheckBox checkBox1;
        private Label label1;
        private ComboBox cmbGrad;
        private TextBox txtNaziv;
        private Label label2;
        private TextBox txtAdresa;
        private TextBox txtUrl;
        private TextBox txtBrojStudenata;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button2;
    }
}