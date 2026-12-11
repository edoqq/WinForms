using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class SekcijeIB240101Servis : BaseServis<SekcijeIB240101>
    {
        public bool PostojiSIstimNazivom(string text)
        {
            return _dbContext.SekcijeIB240101.Select(x=>x.Naziv).Contains(text);    
        }
        public List<SekcijeIB240101> GetAllAktivne()
        {
            return _dbContext.SekcijeIB240101.Where(x => x.Aktivna == true).ToList();
        }
    }
}
