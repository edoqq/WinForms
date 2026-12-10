using Microsoft.Reporting.WinForms;
using Studentska.Data.Modeli;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        private List<StudentiProjektiIB240101> _podaci;
        public frmIzvjestaji(List<StudentiProjektiIB240101> podaci)
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
            _podaci= podaci;
        }

        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {

            dsIzvjestaji.ProjektiDataTable projektitable = new();
            int ukupnodana=0;
            for (int i = 0; i < _podaci.Count; i++)
            {
                projektitable.AddProjektiRow($"{i+1}", _podaci[i].Student.ToString(), _podaci[i].Projekt.ToString(), _podaci[i].StanjePrijave, _podaci[i].RokZavrsetka.ToString(),
                    (_podaci[i].RokZavrsetka - DateTime.Now).Days.ToString());
                var span = _podaci[i].RokZavrsetka - DateTime.Now;
                ukupnodana += span.Days;
            }

            ReportParameterCollection reportParameters = new ReportParameterCollection()
            {
                new ReportParameter("ProsjecanBrojDana",ukupnodana.ToString())
            };
            ReportDataSource reportDataSource = new ReportDataSource()
            {
                Name = "StudentiPrakse",
                Value = projektitable
            };
            reportViewer1.LocalReport.SetParameters(reportParameters);
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.RefreshReport();
        }
    }
}
