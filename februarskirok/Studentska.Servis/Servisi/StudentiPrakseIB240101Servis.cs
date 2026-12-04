using Microsoft.EntityFrameworkCore;
using Studentska.Data.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.Servisi
{
    public class StudentiPrakseIB240101Servis : BaseServis<StudentiPrakseIB240101>
    {
        public StudentiPrakseIB240101 GetByIdSp(int id)
        {
            return _dbContext.StudentiPrakseIB240101
                .Include(x=>x.Student)
                .Include(x=>x.Kompanija)
                .ThenInclude(x=>x.Grad)
                .FirstOrDefault(x => x.Id == id)!;
        }
        public void Dodaj(StudentiPrakseIB240101 novi)
        {
            _dbContext.Add(novi);
            _dbContext.SaveChanges();
        }

        public List<StudentiPrakseIB240101> GetAllForFilter(string status, string imeprezimekompanija)
        {
            return _dbContext.StudentiPrakseIB240101.Include(x => x.Student)
                .Include(x => x.Kompanija)
                .ThenInclude(x => x.Grad)
                .Where(x => (x.Status == status || string.IsNullOrWhiteSpace(status))
                && (string.IsNullOrWhiteSpace(imeprezimekompanija) ||
                x.Student.Ime.Trim().ToLower().Contains(imeprezimekompanija)
                ||x.Student.Prezime.Trim().ToLower().Contains(imeprezimekompanija)
                || x.Kompanija.Naziv.Trim().ToLower().Contains(imeprezimekompanija)
                ))
                
                .ToList();
        }

        public void Obrisi(int id)
        {
            var studentpraksa = GetByIdSp(id);
            _dbContext.Remove(studentpraksa);
            _dbContext.SaveChanges();
        }

        public void Promjeni(int studentpraksa, StudentiPrakseIB240101 novi)
        {
            var studentpraksaobj = GetByIdSp(studentpraksa);
            studentpraksaobj.KompanijaId = novi.KompanijaId;
            studentpraksaobj.StudentId = novi.StudentId;
            studentpraksaobj.Status = novi.Status;
            studentpraksaobj.DatumPromjeneStatusa=novi.DatumPromjeneStatusa;
            _dbContext.Update(studentpraksaobj);
            _dbContext.SaveChanges();
        }

        public int GetBrojDostupnihMjestaZaKompaniju(int selectedValue)
        {
            var lista =  _dbContext.StudentiPrakseIB240101.Where(x=>x.KompanijaId==selectedValue && x.Status!="REALIZOVANA").ToList();
            return lista.Count;
        }

        public bool MozeLiOvajStudentStatus(int id)
        {
            var sp = getStudentPraksaByStudentId(id);
            if(sp.Status!="REALIZOVANA")
                return false;
            return true;
        }
        public StudentiPrakseIB240101 getStudentPraksaByStudentId(int studentId)
        {
            return _dbContext.StudentiPrakseIB240101.FirstOrDefault(x=>x.StudentId==studentId);
        }

        public List<int> GetKompanijeKojeStudentNijeAplicirao(int id)
        {
            var student = getStudentPraksaByStudentId(id);
            return _dbContext.KompanijeIB240101.Where(x => x.Id != student.KompanijaId).Select(x => x.Id).ToList();
        }
    }
}
