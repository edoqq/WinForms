using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.Modeli
{
    public class SekcijeIB240101
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public byte[] Slika { get; set; }
        public int MjesecnaClanarina { get; set; }
        public bool Aktivna { get; set; }
        public string? Napomena { get; set; }
        public override string ToString()
        {
            return Naziv;
        }
    }
}
