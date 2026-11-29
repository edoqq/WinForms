using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Studentska.Data.Modeli
{
    [Table("StudentiKnjigeIB240101")]
    public class StudentiKnjigeIB240101
    {
        public int Id { get; set; }
        public int KnjigaId { get; set; }
        public  KnjigeIB240101 Knjiga { get; set; }
        public  int StudentId { get; set; }
        public Student Student { get; set; }
        public DateTime DatumIznajmljivanja { get; set; }
        public DateTime? DatumVracanja { get; set; } = null;

        public string IndeksImePrezime => Student.IndeksImePrezime;
        public bool Vracena => DatumVracanja == null ? false : true;

        public double BrojDana => (((DatumVracanja ?? DateTime.Now) - DatumIznajmljivanja)).TotalDays;

    }
}
