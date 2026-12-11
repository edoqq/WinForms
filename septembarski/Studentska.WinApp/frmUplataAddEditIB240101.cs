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
    public partial class frmUplataAddEditIB240101 : Form
    {
        private int? _id;
        public frmUplataAddEditIB240101(int? id)
        {
            InitializeComponent();
            if (id is not null)
            {
                _id = (int)id;
                UcitajPodatke();
                UcitajPodakteZaEdit();
            }
            else
            {
                UcitajPodatke();
                UcitajPodatkeZaDodavanje();
            }
        }

        private void UcitajPodatkeZaDodavanje()
        {
            cmbStudent.SelectedIndex = 0;
            cmbSekcija.SelectedIndex = 0;
            cmbMjesec.SelectedIndex = 0;
            nupGodina.Value = DateTime.Now.Year;
            cmbNacinPlacanja.SelectedIndex = 0;
        }

        private void UcitajPodakteZaEdit()
        {
            ClanarineIB240101Servis cs = new();
            var clanarina = cs.GetById((int)_id);
            cmbStudent.SelectedValue = clanarina.StudentId;
            cmbStudent.Enabled = false;
            cmbSekcija.SelectedValue = clanarina.SekcijaId; ;
            cmbSekcija.Enabled = false;
            cmbMjesec.SelectedItem = clanarina.PeriodUplate.Month.ToString();
            nupGodina.Value = clanarina.PeriodUplate.Year;
            cmbNacinPlacanja.SelectedItem = clanarina.NacinPlacanja;
            dateTimePicker1.Value = clanarina.DatumUplate;
            txtIznos.Text = clanarina.IznosUplate.ToString();
        }

        private void UcitajPodatke()
        {
            StudentServis ss = new();
            SekcijeIB240101Servis sks = new();
            cmbStudent.UcitajPodatke(ss.GetAll(), "Id", "IndeksImePrezime");
            cmbSekcija.UcitajPodatke(sks.GetAllAktivne());
            nupGodina.Minimum = 2000;
            nupGodina.Maximum = 2100;


        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void frmUplataAddEditIB240101_Load(object sender, EventArgs e)
        {

        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            ClanarineIB240101Servis cs = new();
            int studentid = (int)cmbStudent.SelectedValue!;
            int iznos;
            if (!int.TryParse(txtIznos.Text, out iznos))
            {
                MessageBox.Show("Greska nije dobar broj");
                return;
            }
            if (iznos <= 0)
            {
                MessageBox.Show("Broj mora biti veci od nula");
                return;
            }
            if (dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("Datum ne moze biti u buducnosti");
                return;
            }
            if (_id is null)
            {
                if (cs.ImaUplataUIstomPeriodu(new DateOnly((int)nupGodina.Value, int.Parse((string)cmbMjesec.SelectedItem!), 1), studentid))
                {
                    MessageBox.Show("Vec ima uplata na ovaj period");
                    return;
                }

            }
            if (_id is null)
            {
                ClanarineIB240101 nova = new ClanarineIB240101()
                {
                    StudentId = studentid,
                    SekcijaId = (int)cmbSekcija.SelectedValue!,
                    DatumUplate = dateTimePicker1.Value,
                    IznosUplate = iznos,
                    NacinPlacanja = cmbNacinPlacanja.SelectedItem! as string,
                    PeriodUplate = new DateOnly((int)nupGodina.Value, int.Parse((string)cmbMjesec.SelectedItem!), 1)
                };
                cs.Add(nova);
                Close();
            }
            else
            {
                ClanarineIB240101 nova = new ClanarineIB240101()
                {
                    DatumUplate = dateTimePicker1.Value,
                    IznosUplate = iznos,
                    NacinPlacanja = cmbNacinPlacanja.SelectedItem! as string,
                    PeriodUplate = new DateOnly((int)nupGodina.Value, int.Parse((string)cmbMjesec.SelectedItem!), 1)
                };
                cs.Promjeni(nova, (int)_id);
                Close();
            }
        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {
            int studentid = (int)cmbStudent.SelectedValue!;
            await Task.Run(async () => await GenerisiUplate(studentid));
            MessageBox.Show("Generisanje zavrseno");
            Close();
        }

        private async Task GenerisiUplate(int studentid)
        {
            ClanarineIB240101Servis cs = new();
            StudentServis ss = new();
            var mogucaDodavanja = cs.DajMogucaDodavanja(studentid);
            var student = ss.GetById(studentid);
            if (mogucaDodavanja.Count <= 0)
            {
                MessageBox.Show("Greska nema mogucih dodavanja");
            }
            else
            {
                for (int i = 0; i < mogucaDodavanja.Count; i++)
                {
                    ClanarineIB240101 nova = new ClanarineIB240101()
                    {
                        StudentId = studentid,
                        SekcijaId = mogucaDodavanja[i].Id,
                        DatumUplate = DateTime.Now,
                        PeriodUplate = DateOnly.FromDateTime(DateTime.Now),
                        NacinPlacanja = "GOTOVINA",
                        IznosUplate = 20
                    };
                    cs.Add(nova);
                    string poruka = $"Evidentirana uplata clanarine {nova.IznosUplate} za sekciju {mogucaDodavanja[i].Naziv} - student {student.IndeksImePrezime}.{Environment.NewLine}";
                    Invoke(() =>
                    {
                        txtGenerisanje.Text += poruka;
                        txtGenerisanje.SelectionStart = txtGenerisanje.Text.Length;
                        txtGenerisanje.ScrollToCaret();
                    });
                    await Task.Delay(300);
                }

            }
        }
    }
}

