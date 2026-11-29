using Microsoft.EntityFrameworkCore;
using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class StudentiKnjigeIB240101Servis : BaseServis<StudentiKnjigeIB240101>
    {
        public void DodajIznajmljivanje(int idstudenta, int idknjige)
        {
            StudentServis ss = new();
            KnjigeIB240101Servis ks = new();
           
            StudentiKnjigeIB240101 nova = new StudentiKnjigeIB240101
            {
                StudentId = idstudenta,
                KnjigaId=idknjige,
                DatumIznajmljivanja=DateTime.Now,
            };
            _dbContext.Add(nova);
            _dbContext.SaveChanges();
        }

        public List<StudentiKnjigeIB240101> GetAllFilter(string? imeprezimeknjiga, bool vracena)
        {
            return _dbContext.StudentiKnjigeIB240101
                .Include(x => x.Student)
                .Include(x => x.Knjiga)
                .Where(x => (
                    (string.IsNullOrWhiteSpace(imeprezimeknjiga))
                    ||
                    (x.Student.Ime.Trim().ToLower().Contains(imeprezimeknjiga)
                    ||
                    (x.Student.Prezime.Trim().ToLower().Contains(imeprezimeknjiga))
                    ||
                    (x.Knjiga.Naziv.Trim().ToLower().Contains(imeprezimeknjiga))
                    )

                    ) && (x.DatumVracanja!=null)==vracena)
                
                .ToList();
        }

        public List<StudentiKnjigeIB240101> GetAllIznajmljivanja()
        {
            return _dbContext.StudentiKnjigeIB240101
               .Include(x => x.Student)
               .Include(x => x.Knjiga)
               .ToList();
        }

        public List<StudentiKnjigeIB240101> GetIznajmljivanjaForStudent(int studentid)
        {
            return _dbContext.StudentiKnjigeIB240101
               .Include(x => x.Student)
               .Include(x => x.Knjiga)
               .Where(x => x.StudentId == studentid)
               .ToList();
        }

        public List <int> GetKnjigeKojeStudentNijeIznajmio(int studentid)
        {
            KnjigeIB240101Servis ks = new();
            var sveknjige = ks.GetAllId();
            var iznajmljeneKnjige = _dbContext.StudentiKnjigeIB240101.Where(x => x.StudentId == studentid).Where(x => x.DatumVracanja == null).Select(x=>x.Id).ToList();
            var neiznajmljenekombinacije = sveknjige.Where(x => !iznajmljeneKnjige.Contains(x)).ToList();
            return neiznajmljenekombinacije;
        }

        public void Vrati(int id)
        {
            var sk = GetById(id);
            sk.DatumVracanja = DateTime.Now;
            _dbContext.SaveChanges();
        }
    }
}
