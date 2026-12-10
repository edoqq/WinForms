using Microsoft.EntityFrameworkCore;
using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class StudentiProjektiIB240101Servis : BaseServis<StudentiProjektiIB240101>
    {
        public StudentiProjektiIB240101 GetByIdsp(int id)
        {
            return _dbContext.StudentiProjektiIB240101.FirstOrDefault(x=>x.Id==id)!;
        }
        public void Arhiviraj(int id)
        {
            var sp=GetByIdsp(id);
           
            sp.Arhivirana = true;
            _dbContext.SaveChanges();
        }
        public List<StudentiProjektiIB240101> GetAll()
        {
            return _dbContext.StudentiProjektiIB240101.Include(x => x.Projekt).Include(x => x.Student).ToList();
        }
        public List<StudentiProjektiIB240101> GetAllForFilter(string imeprezimeprojekt, string stanje, string status)
        {
            return _dbContext.StudentiProjektiIB240101
                .Include(x=>x.Student)
                .Include(x=>x.Projekt)
                .Where(x=>(string.IsNullOrWhiteSpace(imeprezimeprojekt) || x.Student.Ime.Trim().ToLower().Contains(imeprezimeprojekt)
                || x.Student.Prezime.Trim().ToLower().Contains(imeprezimeprojekt) || x.Projekt.Naziv.Trim().ToLower().Contains(imeprezimeprojekt))
                && (stanje=="Sve" || (x.Arhivirana == false ? "Aktivna" : "Arhivirana") == stanje)
                &&(status=="Sve" || x.StatusPrijave==status)
                )
                .ToList();
        }

        public bool PostojiIsti(int studentId, int projektId)
        {
            return _dbContext.StudentiProjektiIB240101.Any(x => (x.StudentId == studentId && x.ProjektId == projektId));
        }

        public bool ImaPrihvacenuPrijavu(int studentId)
        {
            return _dbContext.StudentiProjektiIB240101.Any(x=>(x.StudentId==studentId) && (x.StatusPrijave=="PRIHVACENA"));
        }

        public void Dodaj(StudentiProjektiIB240101 novi)
        {
            _dbContext.Add(novi);
            _dbContext.SaveChanges();
        }

        public void Promjeni(StudentiProjektiIB240101 spobj)
        {
            _dbContext.Update(spobj);
            _dbContext.SaveChanges();
        }

        public bool ImaLiKombinacija(int id, int studentid)
        {
            return _dbContext.StudentiProjektiIB240101.Any(x => x.StudentId == studentid && x.ProjektId == id && (x.StatusPrijave=="PODNESENA" || x.StatusPrijave=="PRIHVACENA") && x.Arhivirana==false);
        }

        //public List<StudentiProjektiIB240101> GetMogucaDodavanja(int studentid)
        //{

        //}
    }
}
