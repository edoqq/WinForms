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
    public partial class frmSekcijaAddIB240101 : Form
    {
        public frmSekcijaAddIB240101()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();  
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image=Image.FromFile(ofd.FileName);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            SekcijeIB240101Servis sks = new();
            int clanarina;
            if(pictureBox1.Image is null)
            {
                MessageBox.Show("Nemate slike", "Greska");
                return;
            }
            if(string.IsNullOrEmpty(txtNaziv.Text) || string.IsNullOrEmpty(txtClanarina.Text) )
            {
                MessageBox.Show("Sva polja su obavezna");
                return;
            }
            if(!int.TryParse(txtClanarina.Text, out clanarina))
            {
                MessageBox.Show("Niste unijeli validnu clanarinu");
                return;
            }
            if(clanarina<=0)
            {
                MessageBox.Show("Clanarina mora biti veca od 0");
                return;
            }
            if(sks.PostojiSIstimNazivom(txtNaziv.Text))
            {
                MessageBox.Show("Vec postoji sekcija s istim nazivom");
                return;
            }
            SekcijeIB240101 nova = new SekcijeIB240101()
            {
                Slika = ImageHelper.ImageToByte(pictureBox1.Image),
                Naziv = txtNaziv.Text,
                Napomena = txtNapomena.Text,
                Aktivna = cbAktivna.Checked,
                MjesecnaClanarina = clanarina,
            };
            sks.Add(nova);
            Close();
        }
        }
    }

