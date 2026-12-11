using Microsoft.Reporting.WinForms;
using Studentska.Data.Modeli;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        private List<ClanarineIB240101> _podaci;
        public frmIzvjestaji()
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
        }
        public frmIzvjestaji(List<ClanarineIB240101> podaci)
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
            _podaci = podaci;
        }
        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {
            dsIzvjestaji.ClanarinaDataTable clanarinatable = new();
            int ukupno = 0;
            for (int i = 0; i< _podaci.Count; i++)
            {
                clanarinatable.AddClanarinaRow($"{i + 1}", _podaci[i].Student.ToString(), _podaci[i].Sekcija.ToString(), _podaci[i].PeriodUplate.ToString("MM'/'yyyy"), _podaci[i].IznosUplate.ToString(), _podaci[i].NacinPlacanja
                    , $"{0}"
                    );
                ukupno += _podaci[i].IznosUplate;
            }
            double prosjecno = (double)ukupno / _podaci.Count;
            ReportParameterCollection reportParameters = new ReportParameterCollection()
            {
                new ReportParameter("UkupnoPlaceno",ukupno.ToString()),
                new ReportParameter("ProsjecnoPlaceno",prosjecno.ToString())
            };
            ReportDataSource reportDataSource = new ReportDataSource()
            {
                Name = "Clanarine",
                Value = clanarinatable
            };
            reportViewer1.LocalReport.SetParameters(reportParameters);  
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.RefreshReport();
        }
    }
}
