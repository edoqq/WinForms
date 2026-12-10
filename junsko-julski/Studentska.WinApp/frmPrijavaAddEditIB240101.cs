using Studentska.Data.Entiteti;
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
    public partial class frmPrijavaAddEditIB240101 : Form
    {
        private int? _spid;
        public frmPrijavaAddEditIB240101(int? id)
        {
            InitializeComponent();
            UcitajPodatke();
            if (id != null)
            {
                _spid = (int)id;
                UcitajPodatkeZaEdit();
            }
            else
            {
                UcitajPodatkeZaDodavanje();
            }

        }

        private void UcitajPodatke()
        {
            StudentServis ss = new();
            ProjektiIB240101Servis ps = new();
            cmbStudent.UcitajPodatke(ss.GetAll(), "Id", "IndeksImePrezime");
            cmbProjekt.UcitajPodatke(ps.GetAllAktivne());
        }

        private void UcitajPodatkeZaDodavanje()
        {

            cmbStatus.SelectedItem = "PODNESENA";
            cmbStatus.Enabled = false;

        }

        private void UcitajPodatkeZaEdit()
        {
            StudentiProjektiIB240101Servis sps = new();
            var sp = sps.GetByIdsp((int)_spid);
            cmbStudent.SelectedValue = sp.StudentId;
            cmbProjekt.SelectedValue = sp.ProjektId;
            cmbStudent.Enabled = false;
            if (!(sp.StatusPrijave == "PODNESENA"))
            {
                cmbProjekt.Enabled = false;
            }
            cmbStatus.SelectedItem = sp.StatusPrijave;
        }

        private void frmPrijavaAddEditIB240101_Load(object sender, EventArgs e)
        {

        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            StudentiProjektiIB240101Servis sps = new();
            ProjektiIB240101Servis ps = new();
            StudentServis ss = new();
            if (_spid is null)
            {
                int studentId = (int)cmbStudent.SelectedValue;
                int projektId = (int)cmbProjekt.SelectedValue;
                var projekt = ps.GetById(projektId);
                if (!ValidirajStoSeMoze())
                {
                    return;
                }
                if (sps.PostojiIsti(studentId, projektId))
                {
                    MessageBox.Show("Vec se prijavio", "Greska", MessageBoxButtons.OK);
                    return;
                }
                if (sps.ImaPrihvacenuPrijavu(studentId))
                {
                    MessageBox.Show("Student vec ima prihvacenu prijavu", "Greska", MessageBoxButtons.OK);
                    return;
                }
                var datumPrijave = dateTimePicker1.Value;
                StudentiProjektiIB240101 novi = new StudentiProjektiIB240101()
                {
                    StudentId = studentId,
                    ProjektId = projektId,
                    StatusPrijave = "PODNESENA",
                    DatumPrijave = dateTimePicker1.Value,
                    DatumPromjeneStatusa = DateTime.Now,
                    Arhivirana = false,

                };
                sps.Dodaj(novi);
                Close();
            }
            else
            {
                if (!ValidirajStoSeMoze())
                {
                    return;
                }
                var spobj = sps.GetByIdsp((int)_spid);
                spobj.ProjektId = (int)cmbProjekt.SelectedValue;
                if (cmbStatus.SelectedItem != spobj.StatusPrijave)
                {
                    spobj.DatumPromjeneStatusa = DateTime.Now;
                }
                if (cmbStatus.SelectedItem == "Zavrsena")
                {
                    spobj.Arhivirana = true;
                }
                spobj.StatusPrijave = cmbStatus.SelectedItem as string;
                spobj.DatumPrijave = dateTimePicker1.Value;
                sps.Promjeni(spobj);
                Close();
            }

        }

        private bool ValidirajStoSeMoze()
        {
            StudentiProjektiIB240101Servis sps = new();
            ProjektiIB240101Servis ps = new();
            int studentId = (int)cmbStudent.SelectedValue;
            int projektId = (int)cmbProjekt.SelectedValue;
            var projekt = ps.GetById(projektId);
            if (dateTimePicker1.Value > projekt.RokZavrsetka)
            {
                MessageBox.Show("Ovaj projekat je vec zavrsio", "Greska", MessageBoxButtons.OK);
                return false;
            }


            return true;
        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {
            int studentid = (int)cmbStudent.SelectedValue!;
            await Task.Run(async () => await GenerisiPrijave(studentid));
            MessageBox.Show("Dodavanje zavrseno", "Uspjeh", MessageBoxButtons.OK);
            Close();
        }

        private async Task GenerisiPrijave(int studentid)
        {
            StudentServis ss = new();
            StudentiProjektiIB240101Servis sps = new();
            ProjektiIB240101Servis ps = new();
            var student = ss.GetById(studentid);
            var dodati = ps.GetMogucaDodavanja(studentid);
            if(dodati.Count <= 0)
            {
                MessageBox.Show("Nema nista za dodati", "Greska", MessageBoxButtons.OK);
            }
            else
            {
                for (int i = 0; i < dodati.Count; i++)
                {
                    StudentiProjektiIB240101 novi = new StudentiProjektiIB240101()
                    {
                        StudentId = studentid,
                        ProjektId = dodati[i].Id,
                        DatumPrijave=DateTime.Now,
                        Arhivirana=false,
                        StatusPrijave="PODNESENA",
                        DatumPromjeneStatusa=DateTime.Now
                    };
                    sps.Dodaj(novi);
                    string poruka = $"Dodata prijava na projekat \"{dodati[i].Naziv}\" - studnetu {student.IndeksImePrezime} \n";
                    Invoke(() =>
                    {
                        textBox1.Text += poruka;
                        textBox1.SelectionStart = textBox1.Text.Length;
                        textBox1.ScrollToCaret();
                    }
                    );
                    await Task.Delay(300);
                }
                
            }
            
               
        }

    }
}
