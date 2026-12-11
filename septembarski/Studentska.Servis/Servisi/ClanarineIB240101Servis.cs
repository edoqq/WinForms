using Microsoft.EntityFrameworkCore;
using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class ClanarineIB240101Servis : BaseServis<ClanarineIB240101>
    {
        public void Obrisi(int id)
        {
            var c = GetById(id);
            _dbContext.Remove(c);   
            _dbContext.SaveChanges();
        }
        public ClanarineIB240101 GetById(int id)
        {
            return _dbContext.ClanarineIB240101.Include(x=>x.Student).Include(x=>x.Sekcija).FirstOrDefault(x => x.Id == id);
        }
        public List<ClanarineIB240101> GetAllForFilter(string studentsekcija, string nacin)
        {
            return _dbContext.ClanarineIB240101
                .Include(x => x.Student)
                .Include(x => x.Sekcija)
                .Where(x=> (string.IsNullOrEmpty(studentsekcija) 
                || x.Student.Ime.Trim().ToLower().Contains(studentsekcija)
                || x.Student.Prezime.Trim().ToLower().Contains(studentsekcija)
                || x.Sekcija.Naziv.Trim().ToLower().Contains(studentsekcija)
                ) && (nacin == "Sve" || x.NacinPlacanja==nacin))
                .ToList();
        }

        public bool ImaUplataUIstomPeriodu(DateOnly datum, int studentid)
        {
            return _dbContext.ClanarineIB240101.Any(x => (x.StudentId == studentid) &&(x.PeriodUplate==datum));
        }

        public void Promjeni(ClanarineIB240101 nova, int id)
        {
            var obj = GetById(id);
            obj.IznosUplate = nova.IznosUplate;
            obj.DatumUplate= nova.DatumUplate;  
            obj.PeriodUplate = nova.PeriodUplate;
            obj.IznosUplate=nova.IznosUplate;
            obj.NacinPlacanja = nova.NacinPlacanja;
            _dbContext.Update(obj);
            _dbContext.SaveChanges();
        }

        public List<SekcijeIB240101> DajMogucaDodavanja(int studentid)
        {
            SekcijeIB240101Servis secs = new();
            var svesek = secs.GetAllAktivne();
            var moguca = svesek.Where(x => !ImaLiKombinacija(studentid, x.Id)).ToList();
            return moguca;
        }

        private bool ImaLiKombinacija(int studentid, int id)
        {
            return _dbContext.ClanarineIB240101.Any(x=>x.StudentId == studentid && x.SekcijaId==id);
        }
    }
}
