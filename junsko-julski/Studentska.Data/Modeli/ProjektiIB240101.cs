using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.Modeli
{
    public class ProjektiIB240101
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public byte[] Slika { get; set; }
        public DateTime RokZavrsetka { get; set; }
        public int MaksimalanBrojStudenata { get; set; }
        public bool Aktivan { get; set; }
        public string? Napomena { get; set; }
        public override string ToString()
        {
            return Naziv;
        }
    }
}
