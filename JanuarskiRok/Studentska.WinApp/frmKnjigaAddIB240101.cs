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
    public partial class frmKnjigaAddIB240101 : Form
    {
        private KnjigeIB240101 knjiga;
        public frmKnjigaAddIB240101(int? id)
        {
            InitializeComponent();
            if (id != null)
            {
                KnjigeIB240101Servis ks = new();
                knjiga = ks.GetById((int)id);
                UcitajPodatke();
            }
        }

        private void UcitajPodatke()
        {
            pictureBox1.Image = ImageHelper.ByteToImage(knjiga.Slika);
            txtKnjiga.Text = knjiga.Naziv;
            txtAutori.Text = knjiga.Autor;
            txtBrojPrimjeraka.Text = knjiga.BrojPrimjeraka.ToString();
        }

        private void frmKnjigaAddIB240101_Load(object sender, EventArgs e)
        {
         
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKnjiga.Text) || string.IsNullOrWhiteSpace(txtAutori.Text) || string.IsNullOrWhiteSpace(txtBrojPrimjeraka.Text) || pictureBox1.Image is null)
            {
                MessageBox.Show("Niste unijeli sva polja", "Nevalidna polja", MessageBoxButtons.OKCancel);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtKnjiga.Text) || string.IsNullOrWhiteSpace(txtAutori.Text) || string.IsNullOrWhiteSpace(txtBrojPrimjeraka.Text) || pictureBox1.Image is null)
            {
                MessageBox.Show("Niste unijeli sva polja", "Nevalidna polja", MessageBoxButtons.OKCancel);
                return;
            }
            KnjigeIB240101Servis ser = new();
            if (knjiga == null)
            {
                byte[] slika = ImageHelper.ImageToByte(pictureBox1.Image);
                string naziv = txtKnjiga.Text;
                string autori = txtAutori.Text;
                var brojPrimjeraka = int.Parse(txtBrojPrimjeraka.Text);
                if(brojPrimjeraka<=0)
                {
                    MessageBox.Show("Broj primjeraka mora biti veci od 0", "Mali broj primjeraka", MessageBoxButtons.OK);
                }
                KnjigeIB240101 nova = new KnjigeIB240101
                {
                    Naziv = naziv,
                    Autor = autori,
                    BrojPrimjeraka = brojPrimjeraka,
                    Slika = slika
                };
                if(ser.Provjeri(nova))
                {
                    MessageBox.Show("Vec postoji ista knjiga", "Knjiga postoji", MessageBoxButtons.OKCancel);
                }
                ser.Add(nova);
                Close();
            }
            if (knjiga != null)
            {
                string naziv = txtKnjiga.Text;
                string autori = txtAutori.Text;
                var brojPrimjeraka = int.Parse(txtBrojPrimjeraka.Text);
                byte[] slika = ImageHelper.ImageToByte(pictureBox1.Image);
                KnjigeIB240101 nova = new KnjigeIB240101
                {
                    Naziv = naziv,
                    Autor = autori,
                    BrojPrimjeraka = brojPrimjeraka,
                    Slika = slika
                };
                if (ser.Provjeri(nova))
                {
                    MessageBox.Show("Vec postoji ista knjiga", "Knjiga postoji", MessageBoxButtons.OKCancel);
                }
                ser.Update(knjiga.Id, nova);
                Close();
            }

        }
    }
}
