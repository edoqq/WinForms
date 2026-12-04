using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.Modeli
{
    public class StudentiPrakseIB240101
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int KompanijaId { get; set; }
        public KompanijeIB240101 Kompanija { get; set; }
        public DateTime DatumPrijave { get; set; }
        public string Status { get; set; }
        public DateTime DatumPromjeneStatusa{ get; set; }
        public string Grad => Kompanija.Grad.Naziv;
    }
}
