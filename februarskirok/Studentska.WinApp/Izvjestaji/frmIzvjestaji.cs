using Microsoft.Reporting.WinForms;
using Studentska.Data.Modeli;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        private List<HelpClass> _podaci;
        public frmIzvjestaji()
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
        }
        public frmIzvjestaji(List<HelpClass> lista)
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
            _podaci = lista;
            
        }
        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {
            ReportParameterCollection reportParameters = new ReportParameterCollection()
            {
                new ReportParameter("BrojPraksi",_podaci.Count.ToString())
            };

            dsIzvjestaji.PraksaDataTable praksaTable = new();

            for (int i = 0; i < _podaci.Count; i++)
            {
                var jednasp = _podaci[i];
                praksaTable.AddPraksaRow($"{i + 1}", jednasp.Student, jednasp.Kompanija, jednasp.Status, jednasp.DatumPromjene.ToShortDateString());
            }

            ReportDataSource reportDataSource = new()
            {
                Name="StudentiPrakse",
                Value=praksaTable
            };
            reportViewer1.LocalReport.SetParameters(reportParameters);
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.RefreshReport();
        }
    }
}
