using Studentska.Data.Modeli;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp
{
    public partial class frmProjektAddIB240101 : Form
    {
        public frmProjektAddIB240101()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProjektiIB240101Servis ps = new();
            var naziv = txtNaziv.Text;
            var napomena = txtNapomena.Text;
            int maksbroj;
            if (!int.TryParse(txtMaksStud.Text, out maksbroj))
            {
                MessageBox.Show("Niste unijeli validan broj", "Greska", MessageBoxButtons.OK);
                return;
            }
            if (pictureBox1.Image is null)
            {
                MessageBox.Show("Slika je obavezna", "Greska", MessageBoxButtons.OK);
                return;
            }
            if (ps.PostojiSIstimNazivom(naziv))
            {
                MessageBox.Show("Vec postoji isti projekt", "Greska", MessageBoxButtons.OK);
                return;
            }
            if (dateTimePicker1.Value < DateTime.Now)
            {
                MessageBox.Show("Datum ne moze biti veci od sadasnjeg", "Greska", MessageBoxButtons.OK);
                return;
            }
            if (maksbroj <= 0)
            {
                MessageBox.Show("Maksimalan broj studenata mora biti veci od 0", "Greska", MessageBoxButtons.OK);
                return;
            }
            ProjektiIB240101 novi = new ProjektiIB240101()
            {
                Naziv = naziv,
                Napomena = napomena,
                MaksimalanBrojStudenata = maksbroj,
                RokZavrsetka = dateTimePicker1.Value,
                Aktivan = checkBox1.Checked,
                Slika = ImageHelper.ImageToByte(pictureBox1.Image)
            };
            ps.Dodaj(novi);
            Close();
        }

        private void frmProjektAddIB240101_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image=Image.FromFile(openFileDialog.FileName);
            }
        }
    }
}
