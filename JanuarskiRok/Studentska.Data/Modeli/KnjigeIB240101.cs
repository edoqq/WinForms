using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.Modeli
{
    
    public class KnjigeIB240101
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Autor { get; set; }
        public int BrojPrimjeraka { get; set; }
        public byte[] Slika { get; set; }
        public string NazivAutor => $"{Naziv} ({Autor})";
        public override string ToString()
        {
            return Naziv;
        }
    }
}
