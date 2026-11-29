using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Reporting.WinForms;
using Studentska.Servis.Servisi;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        private int _studentId;
        public frmIzvjestaji(int studentId = 0)
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
            _studentId = studentId;
        }

        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {
            var sks = new StudentiKnjigeIB240101Servis();
            var ks = new KnjigeIB240101Servis();
            var ss = new StudentServis();
            var student = ss.GetById(_studentId)!;
            var iznajmljeneknjige = sks.GetIznajmljivanjaForStudent(student.Id);
            double ukupnodana = iznajmljeneknjige.Sum(x => x.BrojDana);
            ReportParameterCollection reportparametri = new()
            {
                new ReportParameter("Student", student.IndeksImePrezime),
                new ReportParameter("BrojDana",Math.Round(ukupnodana).ToString()),

            };
            dsIzvjestaji.IznajmljivanjaDataTable iznajmljivanjaData = new();

            for (int i = 0; i < iznajmljeneknjige.Count; i++)
            {
                iznajmljivanjaData.AddIznajmljivanjaRow($"{i + 1}", iznajmljeneknjige[i].Knjiga.NazivAutor, iznajmljeneknjige[i].DatumVracanja==null?"Ne":"Da", iznajmljeneknjige[i].BrojDana.ToString());
            }
            ReportDataSource reportdatasource = new()
            {
                Name="Iznajmljivanja",
                Value=iznajmljivanjaData
            };
            reportViewer1.LocalReport.SetParameters(reportparametri);
            reportViewer1.LocalReport.DataSources.Add(reportdatasource);
            reportViewer1.RefreshReport();
        }
    }
}
