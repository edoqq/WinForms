using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class KompanijeIB240101Servis : BaseServis<KompanijeIB240101>
    {
        public void Dodaj(KompanijeIB240101 kompanija)
        {
            _dbContext.Add(kompanija);
            _dbContext.SaveChanges();
        }

        public List<KompanijeIB240101> GetAllAktivne()
        {
            return _dbContext.KompanijeIB240101.Where(x => x.Aktivna == true).ToList();            
        }

        public bool PostojiKompanijaUIstomGradu(string nazivKompanije, int gradid)
        {
            GradServis gs = new();
            var grad =  gs.GetById(gradid);
            var svekompanije = GetAll();
            return _dbContext.KompanijeIB240101.Any(x => (x.GradId == gradid) && (x.Naziv == nazivKompanije));
            
        }
    }
}
