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
            cmbStanje.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }

        private void UcitajPodatke()
        {
            StudentiProjektiIB240101Servis sps = new();
            string imeprezimeprojekt = textBox1.Text;
            string status = cmbStatus.SelectedItem as string;
            string stanje = cmbStanje.SelectedItem as string;
            var podaci = sps.GetAllForFilter(imeprezimeprojekt.Trim().ToLower()
                , stanje, status
                );
            dataGridView1.DataSource = podaci;
        }

        private void frmPretragaIB240101_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbStanje_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == btnArhiviraj.Index)
            {
                var studentprojekt = dataGridView1.SelectedRows[0].DataBoundItem as StudentiProjektiIB240101;
                if (studentprojekt.Arhivirana == true)
                {
                    MessageBox.Show("Vec je arhivirana", "Arhivirano", MessageBoxButtons.OK);
                    return;
                }
                StudentiProjektiIB240101Servis sps = new();
                sps.Arhiviraj(studentprojekt.Id);
                UcitajPodatke();
            }
        }

        private void btnNoviProjekt_Click(object sender, EventArgs e)
        {
            frmProjektAddIB240101 nova = new();
            nova.ShowDialog();
            UcitajPodatke();
        }

        private void btnNovaPrijava_Click(object sender, EventArgs e)
        {
            frmPrijavaAddEditIB240101 prijava = new frmPrijavaAddEditIB240101(null);
            prijava.ShowDialog();
            UcitajPodatke();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var sp = dataGridView1.SelectedRows[0].DataBoundItem as StudentiProjektiIB240101;
            frmPrijavaAddEditIB240101 prijava = new frmPrijavaAddEditIB240101(sp.Id);
            prijava.ShowDialog();
            UcitajPodatke();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            StudentiProjektiIB240101Servis sps = new();
            string imeprezimeprojekt = textBox1.Text;
            string status = cmbStatus.SelectedItem as string;
            string stanje = cmbStanje.SelectedItem as string;
            var podaci = sps.GetAllForFilter(imeprezimeprojekt.Trim().ToLower()
                , stanje, status
                );
            frmIzvjestaji izvjestaj = new(podaci);
            izvjestaj.ShowDialog();
        }
    }
}
