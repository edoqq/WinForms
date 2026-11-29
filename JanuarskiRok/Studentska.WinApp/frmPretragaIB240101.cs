using Studentska.Data.Modeli;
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

namespace Studentska.WinApp
{
    public partial class frmPretragaIB240101 : Form
    {
        public frmPretragaIB240101()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            string? imeprezimeknjiga = txtImeKnjiga.Text.Trim().ToLower();
            bool vracena = cbVracena.Checked;
            StudentiKnjigeIB240101Servis sks = new();
            dataGridView1.DataSource = sks.GetAllFilter(imeprezimeknjiga, vracena);
        }

        private void frmPretragaIB240101_Load(object sender, EventArgs e)
        {

        }

        private void txtImeKnjiga_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cbVracena_CheckedChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == btnVrati.Index)
            {
                var studentknjiga = (StudentiKnjigeIB240101)dataGridView1.SelectedRows[0].DataBoundItem;
                StudentiKnjigeIB240101Servis ser = new();
                if (studentknjiga.Vracena != true)
                {
                    ser.Vrati(studentknjiga.Id);
                    UcitajPodatke();
                }
            }

        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {

            frmKnjigaAddIB240101 forma = new frmKnjigaAddIB240101(null);
            forma.ShowDialog();
            UcitajPodatke();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var studentkjiga = (StudentiKnjigeIB240101)dataGridView1.SelectedRows[0].DataBoundItem;
            int knjigaid = (int)studentkjiga.KnjigaId;
            frmKnjigaAddIB240101 forma = new frmKnjigaAddIB240101(knjigaid);
            forma.ShowDialog();
            UcitajPodatke();
        }

        private void btnIznajmljivanja_Click(object sender, EventArgs e)
        {
            frmIznajmljivanjaIB240101 forma = new();
            forma.ShowDialog();
            UcitajPodatke();
        }
    }
}
