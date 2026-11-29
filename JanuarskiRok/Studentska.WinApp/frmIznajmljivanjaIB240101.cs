using Studentska.Data.Entiteti;
using Studentska.Data.Modeli;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Helpers;
using Studentska.WinApp.Izvjestaji;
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
    public partial class frmIznajmljivanjaIB240101 : Form
    {
        public frmIznajmljivanjaIB240101()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            UcitajPodatke();

        }

        private void UcitajPodatke()
        {
            KnjigeIB240101Servis ks = new();
            StudentServis ss = new();
            cmbKnjiga.DataSource = ks.GetAll();
            cmbKnjiga.SelectedIndex = 0;
            cmbStudent.DataSource = ss.GetAll();
            cmbStudent.SelectedIndex = 0;
            StudentiKnjigeIB240101Servis sks = new();
            dataGridView1.DataSource = sks.GetAllIznajmljivanja();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnIznajmi_Click(object sender, EventArgs e)
        {
            var student = cmbStudent.SelectedValue as Student;
            var knjiga = cmbKnjiga.SelectedValue as KnjigeIB240101;
            StudentiKnjigeIB240101Servis sks = new();
            var neiznajmljene = sks.GetKnjigeKojeStudentNijeIznajmio(student.Id);
            if (!neiznajmljene.Contains(knjiga.Id))
            {
                MessageBox.Show("Knjiga je vec iznajmljena", "Error", MessageBoxButtons.OK);
                return;
            }
            var sveknjige = sks.GetAll();
            var broj = sveknjige.Where(x => x.KnjigaId == knjiga.Id && x.DatumVracanja==null).ToList().Count;
            if(broj>=knjiga.BrojPrimjeraka)
            {
                MessageBox.Show("Sve knjige su iznajmljene", "Nemamo vise ovih knjiga", MessageBoxButtons.OK);
                return;
            }
            sks.DodajIznajmljivanje(student.Id, knjiga.Id);
            UcitajPodatke();
        }

        private void frmIznajmljivanjaIB240101_Load(object sender, EventArgs e)
        {

        }

        private void btnPotvrda_Click(object sender, EventArgs e)
        {
            var student = cmbStudent.SelectedValue as Student;
            frmIzvjestaji novi = new(student.Id);
            gbtextBox1.Text = "";
            novi.ShowDialog();
        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {
            var student = cmbStudent.SelectedValue as Student;
            await Task.Run(async () => await GenerisiIznajmljivanja(student.Id));
            MessageBox.Show("Generisanje gotovo", "Gotovo", MessageBoxButtons.OK);
            UcitajPodatke();
        }
        private async Task GenerisiIznajmljivanja(int studentid)
        {
            StudentiKnjigeIB240101Servis sks = new();
            KnjigeIB240101Servis ks = new();
            StudentServis ss = new();

            var student = ss.GetById(studentid);
            var neiznajmljeneknjige = sks.GetKnjigeKojeStudentNijeIznajmio(studentid);

            for (int i = 0;i<neiznajmljeneknjige.Count; i++)
            {
                sks.DodajIznajmljivanje(studentid, neiznajmljeneknjige[i]);

                Task.Delay(1000);
                string poruka = $"Za {student.IndeksImePrezime} dodata je knjiga {ks.GetById((neiznajmljeneknjige[i])).Naziv}";
                LogirajPoruku(poruka);
            }

        }

        private void LogirajPoruku(string poruka)
        {
            Invoke(() =>
            {
                gbtextBox1.Text += poruka;
                gbtextBox1.SelectionStart = gbtextBox1.Text.Length;
                gbtextBox1.ScrollToCaret();
            });
        
        }
    }
}
