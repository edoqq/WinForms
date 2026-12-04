using Studentska.Data.Entiteti;
using Studentska.Data.Modeli;
using Studentska.Servis.Servisi;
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
    public partial class frmPretragaIB240101 : Form
    {
        public frmPretragaIB240101()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            cmbStatus.SelectedIndex = 0;
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            StudentiPrakseIB240101Servis sps = new();
            var status = cmbStatus.SelectedItem as string;
            var studentilikompanija = txtImePrzimeKompanija.Text;
            dataGridView1.DataSource = sps.GetAllForFilter(status, studentilikompanija);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == btnObrisi.Index)
            {
                StudentiPrakseIB240101Servis sks = new();
                var studentpraksa = dataGridView1.SelectedRows[0].DataBoundItem as StudentiPrakseIB240101;
                sks.Obrisi(studentpraksa.Id);
                UcitajPodatke();
            }
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            frmKompanijaAddIB240101 forma = new();
            forma.ShowDialog();
            UcitajPodatke();
        }

        private void btnPraksa_Click(object sender, EventArgs e)
        {
            frmPraksaAddEdit forma = new(null);
            forma.ShowDialog();
            UcitajPodatke();
        }

        private void frmPretragaIB240101_Load(object sender, EventArgs e)
        {

        }

        private void txtImePrzimeKompanija_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var studentpraksa = dataGridView1.SelectedRows[0].DataBoundItem as StudentiPrakseIB240101;
            frmPraksaAddEdit forma = new(studentpraksa.Id);
            forma.ShowDialog();
            UcitajPodatke();
        }

        private void btnPotvrda_Click(object sender, EventArgs e)
        {
            var lista = DajPodatkeZaReport();
            frmIzvjestaji novi = new frmIzvjestaji(lista);
            novi.ShowDialog();
        }

        private List<HelpClass> DajPodatkeZaReport()
        {
            List<HelpClass> modeli = new List<HelpClass>(); 
            for (int i = 0; i< dataGridView1.Rows.Count; i++)
            {
                var sp = dataGridView1.Rows[i].DataBoundItem as StudentiPrakseIB240101;
                HelpClass novi = new HelpClass()
                {
                    Rb = i+1,
                    Student = sp.Student.ToString(),
                    Kompanija = sp.Kompanija.ToString(),
                    Status = sp.Status,
                    DatumPromjene=sp.DatumPromjeneStatusa
                };
                modeli.Add(novi);
            }

            return modeli;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
