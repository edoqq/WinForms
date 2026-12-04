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
    public partial class frmPraksaAddEdit : Form
    {
        private int? _studentpraksa;

        

        public frmPraksaAddEdit(int? studentpraksa)
        {
            InitializeComponent();
            _studentpraksa = studentpraksa;
            if (studentpraksa is null)
            {
                UcitajPodatkeZaDodavanje();
            }
            else
            {
                UcitajPodatkeZaEdit();

            }
        }

        private void UcitajPodatkeZaEdit()
        {
            KompanijeIB240101Servis ks = new();
            StudentServis ss = new();
            StudentiPrakseIB240101Servis sps = new();
            var studentpraksa = sps.GetByIdSp((int)_studentpraksa);
            //cmbKompanija.DataSource = ks.GetAllAktivne();
            cmbStudent.UcitajPodatke(ss.GetAll(), "Id", "IndeksImePrezime");
            cmbKompanija.UcitajPodatke(ks.GetAllAktivne());
            cmbKompanija.SelectedValue = studentpraksa.KompanijaId;
            cmbStudent.SelectedValue = studentpraksa.StudentId;
            cmbStatus.SelectedItem = studentpraksa.Status;
        }

        private void UcitajPodatkeZaDodavanje()
        {
            KompanijeIB240101Servis ks = new();
            StudentServis ss = new();
            cmbKompanija.UcitajPodatke(ks.GetAllAktivne());
            cmbStudent.UcitajPodatke(ss.GetAll(), "Id", "IndeksImePrezime");
            cmbKompanija.SelectedIndex = 0;
            cmbStudent.SelectedIndex = 0;
            cmbStatus.SelectedItem = "PODNESENA";
            cmbStatus.Enabled = false;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frmPraksaAddEdit_Load(object sender, EventArgs e)
        {

        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (_studentpraksa is null)
            {
                StudentiPrakseIB240101Servis sps = new();
                var student = (int)cmbStudent.SelectedValue;
                var kompanija = (int)cmbKompanija.SelectedValue;
                string status = cmbStatus.SelectedItem as string;
                DateTime datum = dateTimePicker1.Value;
                if (!Validiraj())
                {
                    return;
                }

                StudentiPrakseIB240101 novi = new()
                {
                    StudentId = student,
                    KompanijaId = kompanija,
                    DatumPrijave = datum,
                    Status = status,
                    DatumPromjeneStatusa = DateTime.Now
                };
                sps.Dodaj(novi);

            }
            else
            {
                StudentiPrakseIB240101Servis sps = new();
                int student = (int)cmbStudent.SelectedValue;
                int kompanija = (int)cmbKompanija.SelectedValue;
                string status = cmbStatus.SelectedItem as string;
                DateTime datum = dateTimePicker1.Value;
                StudentiPrakseIB240101 zaPromjenu;
                if (!Validiraj())
                {
                    return;
                }
                if (status != sps.GetByIdSp((int)_studentpraksa).Status)
                {
                    StudentiPrakseIB240101 novi = new()
                    {
                        StudentId = student,
                        KompanijaId = kompanija,
                        DatumPrijave = datum,
                        Status = status,
                        DatumPromjeneStatusa = DateTime.Now
                    };
                    zaPromjenu = novi;
                }
                else
                {
                    StudentiPrakseIB240101 novi = new()
                    {
                        StudentId = student,
                        KompanijaId = kompanija,
                        DatumPrijave = datum,
                        Status = status,
                        DatumPromjeneStatusa = DateTime.Now
                    };
                    zaPromjenu = novi;
                }
                sps.Promjeni((int)_studentpraksa, zaPromjenu);
            }
            Close();
        }

        private bool Validiraj()
        {
            StudentiPrakseIB240101Servis sps = new();
            int brojZauzetihMjesta = sps.GetBrojDostupnihMjestaZaKompaniju((int)cmbKompanija.SelectedValue);
            KompanijeIB240101Servis ks = new();
            var kompanija = ks.GetById((int)cmbKompanija.SelectedValue);
            if (brojZauzetihMjesta >= kompanija.MaksimalanBrojStudenata)
            {
                MessageBox.Show("Predjen broj studenata, morate neku praksu realizovati prvo", "Greska", MessageBoxButtons.OK);
                return false;
            }
            if (_studentpraksa is not null)
            {
                int student = (int)cmbStudent.SelectedValue;
                if (!sps.MozeLiOvajStudentStatus(student))
                {
                    MessageBox.Show("Morate realizovati postojecu praksu", "Greska", MessageBoxButtons.OK);
                    return false;
                }

            }
            return true;
        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {
            StudentServis ss = new();
            var studentid =(int) cmbStudent.SelectedValue;
            Student student = ss.GetById(studentid);
            await Task.Run(async () => await GenerisiPrakse(student));
            
        }

        private async Task GenerisiPrakse(Student student)
        {
            StudentServis ss = new();
            StudentiPrakseIB240101Servis sps = new();
            KompanijeIB240101Servis ks = new(); 
            var dostupne = sps.GetKompanijeKojeStudentNijeAplicirao(student.Id);
            int brojac = 1;
            foreach( var kompanija in dostupne)
            {
                StudentiPrakseIB240101 sp = new()
                {
                    StudentId = student.Id,
                    KompanijaId = kompanija,
                    Status="PODNESENA",
                    DatumPrijave= DateTime.Now,
                    DatumPromjeneStatusa = DateTime.Now,
                };
                sps.Dodaj(sp);
                var studid = sp.StudentId;
                var student1 = ss.GetById(studid);
                var kompan = ks.GetById(sp.KompanijaId);
                Invoke(() =>
                {
                    gbtxtInfo.Text += $"{brojac}->{DateTime.Now} - kreiran zahtjev za praksu {student1.Indeks}-{student1.Ime} {student1.Prezime} u kompaniji {kompan.Naziv} \n";
                    gbtxtInfo.SelectionStart=gbtxtInfo.Text.Length;
                    gbtxtInfo.ScrollToCaret();
                });
                await Task.Delay(300);
                brojac++;
            }
            MessageBox.Show("Uspjesno zavrseno", "Gotovo", MessageBoxButtons.OK);
        }
    }
}
