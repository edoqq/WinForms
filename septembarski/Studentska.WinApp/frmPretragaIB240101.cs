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
            UcitajPodatke();
            cmbNacin.SelectedIndex = 0;
        }

        private void UcitajPodatke()
        {
            ClanarineIB240101Servis cs = new();
            string studentsekcija = txtStudentSekcija.Text;
            var nacin = cmbNacin.SelectedItem! as string;
            dataGridView1.DataSource = cs.GetAllForFilter(studentsekcija.Trim().ToLower(), nacin);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == btnObrisi.Index)
            {
                ClanarineIB240101Servis cs = new();
                var c = dataGridView1.SelectedRows[0].DataBoundItem as ClanarineIB240101;
                if (MessageBox.Show("Da li ste sigurni da zelite obrisati zapis", "Pitanje", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    cs.Obrisi(c.Id);
                UcitajPodatke();
            }
        }

        private void frmPretragaIB240101_Load(object sender, EventArgs e)
        {

        }

        private void txtStudentSekcija_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbNacin_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void btnNovaSekcija_Click(object sender, EventArgs e)
        {
            frmSekcijaAddIB240101 nova = new frmSekcijaAddIB240101();
            nova.ShowDialog();
            UcitajPodatke();
        }

        private void btnNovaUplata_Click(object sender, EventArgs e)
        {
            frmUplataAddEditIB240101 nova = new frmUplataAddEditIB240101(null);
            nova.ShowDialog();
            UcitajPodatke();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            var c = dataGridView1.SelectedRows[0].DataBoundItem as ClanarineIB240101;
            frmUplataAddEditIB240101 nova = new frmUplataAddEditIB240101(c.Id);
            nova.ShowDialog();
            UcitajPodatke();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ClanarineIB240101Servis cs = new();
            string studentsekcija = txtStudentSekcija.Text;
            var nacin = cmbNacin.SelectedItem! as string;
            List<ClanarineIB240101> podaci = cs.GetAllForFilter(studentsekcija.Trim().ToLower(), nacin);
            frmIzvjestaji forma = new frmIzvjestaji(podaci);
            forma.ShowDialog();
            UcitajPodatke();
        }
    }
}
