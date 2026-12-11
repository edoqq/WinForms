using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.Modeli
{
    public class ClanarineIB240101
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public SekcijeIB240101 Sekcija { get; set; }
        public int SekcijaId { get; set; }
        public DateTime DatumUplate { get; set; }
        public DateOnly PeriodUplate { get; set; }
        public int IznosUplate { get; set; }
        public string NacinPlacanja { get; set; }
        public string Period => PeriodUplate.ToString("MM'/'yyyy");
    }
}
