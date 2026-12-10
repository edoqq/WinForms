using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class ProjektiIB240101Servis : BaseServis<ProjektiIB240101>
    {
        public void Dodaj(ProjektiIB240101 novi)
        {
            _dbContext.Add(novi);
            _dbContext.SaveChanges();
        }

        public List<ProjektiIB240101> GetAllAktivne()
        {
            return _dbContext.ProjektiIB240101.Where(x=>x.Aktivan==true).ToList();
        }

        public List<ProjektiIB240101> GetMogucaDodavanja(int studentid)
        {
            var svi = GetAllAktivne();
            StudentiProjektiIB240101Servis sps = new();
            var svisdatumom = svi.Where(x=>x.RokZavrsetka > DateTime.Now);
            return svisdatumom.Where(x => (!sps.ImaLiKombinacija(x.Id, studentid))).ToList();

        }

        public bool PostojiSIstimNazivom(string naziv)
        {
            var svi = _dbContext.ProjektiIB240101.Select(x => x.Naziv).ToList();
            return svi.Contains(naziv);
        }
    }
}
