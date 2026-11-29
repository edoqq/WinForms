namespace Studentska.WinApp
{
    partial class frmKnjigaAddIB240101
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
            label1 = new Label();
            txtKnjiga = new TextBox();
            button1 = new Button();
            label2 = new Label();
            txtAutori = new TextBox();
            label3 = new Label();
            txtBrojPrimjeraka = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(266, 426);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(324, 49);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 1;
            label1.Text = "Naziv Knjige:";
            // 
            // txtKnjiga
            // 
            txtKnjiga.Location = new Point(324, 72);
            txtKnjiga.Name = "txtKnjiga";
            txtKnjiga.Size = new Size(280, 27);
            txtKnjiga.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(656, 377);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Sacuvaj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(324, 147);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 1;
            label2.Text = "Autori:";
            // 
            // txtAutori
            // 
            txtAutori.Location = new Point(324, 170);
            txtAutori.Name = "txtAutori";
            txtAutori.Size = new Size(280, 27);
            txtAutori.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(324, 268);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 1;
            label3.Text = "Broj Primjeraka:";
            // 
            // txtBrojPrimjeraka
            // 
            txtBrojPrimjeraka.Location = new Point(324, 291);
            txtBrojPrimjeraka.Name = "txtBrojPrimjeraka";
            txtBrojPrimjeraka.Size = new Size(280, 27);
            txtBrojPrimjeraka.TabIndex = 2;
            // 
            // frmKnjigaAddIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(txtBrojPrimjeraka);
            Controls.Add(label3);
            Controls.Add(txtAutori);
            Controls.Add(label2);
            Controls.Add(txtKnjiga);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmKnjigaAddIB240101";
            Text = "frmKnjigaAddIB240101";
            Load += frmKnjigaAddIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtKnjiga;
        private Button button1;
        private Label label2;
        private TextBox txtAutori;
        private Label label3;
        private TextBox txtBrojPrimjeraka;
    }
}