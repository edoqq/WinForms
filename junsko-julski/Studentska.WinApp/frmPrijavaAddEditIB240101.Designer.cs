namespace Studentska.WinApp
{
    partial class frmPrijavaAddEditIB240101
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
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            btnGenerisi = new Button();
            dateTimePicker1 = new DateTimePicker();
            cmbStudent = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cmbProjekt = new ComboBox();
            label3 = new Label();
            cmbStatus = new ComboBox();
            label4 = new Label();
            btnSacuvaj = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(28, 223);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(708, 196);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(696, 164);
            textBox1.TabIndex = 4;
            // 
            // btnGenerisi
            // 
            btnGenerisi.Location = new Point(28, 155);
            btnGenerisi.Name = "btnGenerisi";
            btnGenerisi.Size = new Size(170, 29);
            btnGenerisi.TabIndex = 1;
            btnGenerisi.Text = "Generisi prijave";
            btnGenerisi.UseVisualStyleBackColor = true;
            btnGenerisi.Click += btnGenerisi_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(28, 94);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(288, 27);
            dateTimePicker1.TabIndex = 2;
            // 
            // cmbStudent
            // 
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(28, 30);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(288, 28);
            cmbStudent.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 9);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 5;
            label1.Text = "Student";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 71);
            label2.Name = "label2";
            label2.Size = new Size(106, 20);
            label2.TabIndex = 6;
            label2.Text = "Datum prijave:";
            // 
            // cmbProjekt
            // 
            cmbProjekt.FormattingEnabled = true;
            cmbProjekt.Location = new Point(324, 30);
            cmbProjekt.Name = "cmbProjekt";
            cmbProjekt.Size = new Size(288, 28);
            cmbProjekt.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(324, 9);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 5;
            label3.Text = "Projekt";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.ImeMode = ImeMode.NoControl;
            cmbStatus.Items.AddRange(new object[] { "PODNESENA", "PRIHVACENA", "ODBIJENA", "ZAVRSENA" });
            cmbStatus.Location = new Point(324, 93);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(288, 28);
            cmbStatus.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(324, 72);
            label4.Name = "label4";
            label4.Size = new Size(97, 20);
            label4.TabIndex = 5;
            label4.Text = "Status Prijave";
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(567, 155);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(106, 29);
            btnSacuvaj.TabIndex = 1;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // frmPrijavaAddEditIB240101
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cmbStatus);
            Controls.Add(cmbProjekt);
            Controls.Add(cmbStudent);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnSacuvaj);
            Controls.Add(btnGenerisi);
            Controls.Add(groupBox1);
            Name = "frmPrijavaAddEditIB240101";
            Text = "frmPrijavaAddEditIB240101";
            Load += frmPrijavaAddEditIB240101_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private Button btnGenerisi;
        private DateTimePicker dateTimePicker1;
        private ComboBox cmbStudent;
        private Label label1;
        private Label label2;
        private ComboBox cmbProjekt;
        private Label label3;
        private ComboBox cmbStatus;
        private Label label4;
        private Button btnSacuvaj;
    }
}