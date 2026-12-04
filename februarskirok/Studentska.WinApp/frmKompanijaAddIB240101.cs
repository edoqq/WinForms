using Studentska.Data.Entiteti;
using Studentska.Data.Modeli;
using Studentska.WinApp.Helpers;
using Studentska.Servis.Servisi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Studentska.WinApp
{
    public partial class frmKompanijaAddIB240101 : Form
    {
        public frmKompanijaAddIB240101()
        {
            InitializeComponent();
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            GradServis gs = new();
            var gradovi = gs.GetAll();
            cmbGrad.DataSource = gradovi;
            cmbGrad.SelectedIndex = 0;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image=Image.FromFile(openFileDialog.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            KompanijeIB240101Servis ks = new();
            string naziv = txtNaziv.Text;
            var grad = cmbGrad.SelectedValue as Grad;
            string adresa = txtAdresa.Text;
            string url = txtUrl.Text;
            int brojstudenata;
            if (!int.TryParse(txtBrojStudenata.Text,out brojstudenata))
            {
                MessageBox.Show("Niste unijeli validan broj", "Greska", MessageBoxButtons.OK);
                return;
            }

            bool aktivan = checkBox1.Checked;
            if(string.IsNullOrWhiteSpace(naziv) || grad == null || string.IsNullOrWhiteSpace(adresa) || string.IsNullOrWhiteSpace(url) || pictureBox1.Image is null)
            {
                MessageBox.Show("Sva polja su obavezna", "Greska", MessageBoxButtons.OK);
                return;
            }
            var slika = ImageHelper.ImageToByte(pictureBox1.Image);
            if (ks.PostojiKompanijaUIstomGradu(naziv, grad.Id))
            {
                MessageBox.Show("Vec postoji ista kompanija", "Postojeca kompanija",MessageBoxButtons.OK);
                return;
            }
            if (!Regex.IsMatch(url,@"^www\.[A-Za-z]{2,}\.[A-Za-z]{2,}$"))
            {
                MessageBox.Show("Url nije validan", "Greska", MessageBoxButtons.OK);
                return;
            }
            if(brojstudenata<0)
            {
                MessageBox.Show("Maksimalan broj studenata mora biti veci od 0", "Greska", MessageBoxButtons.OK);
                return;
            }
            KompanijeIB240101 kompanija = new()
            {
                Naziv=naziv,
                GradId=grad.Id,
                Adresa=adresa,
                Url=url,
                MaksimalanBrojStudenata=brojstudenata,
                Slika=slika,
                Aktivna=aktivan,
            };
            ks.Dodaj(kompanija);
            Close();
        }

        
    }
}
