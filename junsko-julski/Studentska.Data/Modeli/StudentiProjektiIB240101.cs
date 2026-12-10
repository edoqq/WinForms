using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.Modeli
{
    public class StudentiProjektiIB240101
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        public int StudentId { get; set; }
        public ProjektiIB240101 Projekt { get; set; }
        public int ProjektId { get; set; }
        public DateTime DatumPrijave { get; set; }
        public string StatusPrijave { get; set; }
        public DateTime DatumPromjeneStatusa { get; set; }
        public bool Arhivirana { get; set; }
        public string StanjePrijave => Arhivirana == false ? "Aktivna" : "Arhivirana";
        public DateTime RokZavrsetka => Projekt.RokZavrsetka;
    }
}
