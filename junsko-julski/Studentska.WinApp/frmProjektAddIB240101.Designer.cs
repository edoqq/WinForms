namespace Studentska.WinApp
{
    partial class frmProjektAddIB240101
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
            txtNaziv = new TextBox();
            button1 = new Button();
            checkBox1 = new CheckBox();
            dateTimePicker1 = new DateTimePicker();
            txtNapomena = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtMaksStud = new TextBox();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(24, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(260, 252);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.DoubleClick += pictureBox1_DoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 6);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 1;
            label1.Text = "Logo:";
            label1.Click += label1_Click;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(307, 39);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(383, 27);
            txtNaziv.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(627, 328);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Sacuvaj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(496, 333);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(80, 24);
            checkBox1.TabIndex = 4;
            checkBox1.Text = "Aktivan";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(307, 264);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(223, 27);
            dateTimePicker1.TabIndex = 5;
            // 
            // txtNapomena
            // 
            txtNapomena.Location = new Point(307, 106);
            txtNapomena.Multiline = true;
            txtNapomena.Name = "txtNapomena";
            txtNapomena.Size = new Size(383, 99);
            txtNapomena.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(307, 16);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Naziv";
            label2.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(307, 83);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 1;
            label3.Text = "Napomena";
            label3.Click += label1_Click;
            // 
            // txtMaksStud
            // 
            txtMaksStud.Location = new Point(555, 264);
            txtMaksStud.Name = "txtMaksStud";
            txtMaksStud.Size = new Size(166, 27);
            txtMaksStud.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(307, 231);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 1;
            label4.Text = "Rok zavrsetka:";
            label4.Click += label1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(555, 241);
            label5.Name = "label5";
            label5.Size = new Size(161, 20);
            label5.TabIndex = 1;
            label5.Text = "Maksimalno studenata:";
            label5.Click += label1_Click;
            // 
            // frmProjektAddIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(checkBox1);
            Controls.Add(button1);
            Controls.Add(txtNapomena);
            Controls.Add(txtMaksStud);
            Controls.Add(txtNaziv);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmProjektAddIB240101";
            Text = "frmProjektAddIB240101";
            Load += frmProjektAddIB240101_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtNaziv;
        private Button button1;
        private CheckBox checkBox1;
        private DateTimePicker dateTimePicker1;
        private TextBox txtNapomena;
        private Label label2;
        private Label label3;
        private TextBox txtMaksStud;
        private Label label4;
        private Label label5;
    }
}