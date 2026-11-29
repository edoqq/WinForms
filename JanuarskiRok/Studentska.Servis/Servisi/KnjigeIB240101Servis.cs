using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class KnjigeIB240101Servis : BaseServis<KnjigeIB240101>
    {
        public List<int> GetAllId()
        {
            return _dbContext.KnjigeIB240101.Select(x => x.Id).ToList();
        }

        public bool Provjeri(KnjigeIB240101 nova)
        {
            var sve = GetAll();
            var postojiNaziv = _dbContext.KnjigeIB240101.Where(x => x.Naziv == nova.Naziv).ToList();
            var postoji = postojiNaziv.Where(x=>x.Autor==nova.Autor).ToList();
            return postoji.Any();
        }

        public void Update(int id, KnjigeIB240101 nova)
        {
            var knjiga = GetById(id);
            knjiga.Naziv = nova.Naziv;
            knjiga.Autor = nova.Autor;
            knjiga.BrojPrimjeraka = nova.BrojPrimjeraka;
            knjiga.Slika = nova.Slika;
            _dbContext.SaveChanges();
        }
    }
}
