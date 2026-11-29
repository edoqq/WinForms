using Studentska.Data.Entiteti;

namespace Studentska.Servis.Servisi
{
    public class StudentServis : BaseServis<Student>
    {
        public List<int> GetAllId()
        {
            return _dbContext.Studenti.Select(x => x.Id).ToList();
        }

        public int GetBrojStudenata()
        {
            return _dbContext.Studenti.Count();
        }

    }
}
