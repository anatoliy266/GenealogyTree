using GenealogyTree.DB.Models;
using GenealogyTree.DBContext;
using GenealogyTree.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GenealogyTree.Services
{
    public class GenealogyDBRepositoryService
    {

        private readonly GenealogyDBContext _db;
        public GenealogyDBRepositoryService(GenealogyDBContext db) => _db = db;

        #region PersonData
        public int CreatePersonData(PersonDTO person)
        {
            var entry = _db.PersonData.Add(person.ToDBData());
            _db.SaveChanges();
            return entry.Entity.Id;
        }
        public bool DeletePersonData(int id)
        {
            var person = _db.PersonData.Find(id);
            if (person == null) return false;
            _db.PersonData.Remove(person);
            return _db.SaveChanges() > 0;
        }
        public int UpdatePersonData(PersonDTO person, int id)
        {
            var pDto = person.ToDBData();

            var pDb = _db.PersonData.Find(id);
            if (pDb == null) return -1;
            if (pDto.Name != null) pDb.Name = pDto.Name;
            if (pDto.Age != null) pDb.Age = pDto.Age;
            if (pDto.Birthday != null) pDb.Birthday = pDto.Birthday;
            if (pDto.Sex != DB.Models.Sex.Undefined) pDb.Sex = pDto.Sex;

            if ((pDto.FatherId.HasValue && !CycleCheck(pDb.Id, pDto.FatherId.Value))) pDb.FatherId = pDto.FatherId;
            if ((pDto.MotherId.HasValue && !CycleCheck(pDb.Id, pDto.MotherId.Value)) && pDto.MotherId.HasValue) pDb.MotherId = pDto.MotherId;

            //_db.SaveChanges();
            return _db.SaveChanges() > 0 ? id : -1;
        }

        public List<PersonDTO> ReadAllPersonData()
        {
            return _db.PersonData.AsNoTracking().Select(x => x.ToDTO()).ToList();
        }
        #endregion

        private bool CycleCheck(int personId, int refId)
        {
            var seen = new HashSet<int>();
            var stack = new Stack<int>();
            stack.Push(refId);

            while (stack.Count > 0)
            {
                var id = stack.Pop();
                if (id == personId) return true;
                if (!seen.Add(id)) continue;

                var person = _db.PersonData
                    .Where(x => x.Id == id)
                    .Select(x => new { x.FatherId, x.MotherId })
                    .FirstOrDefault();
                if (person == null) continue;

                if (person.FatherId.HasValue) stack.Push(person.FatherId.Value);
                if (person.MotherId.HasValue) stack.Push(person.MotherId.Value);
            }
            return false;
        }
    }

    public static class Helper
    {
        public static PersonDTO ToDTO(this PersonData person)
        {
            return new PersonDTO
            {
                Age = person.Age,
                Birthday = person.Birthday,
                Father = person.FatherId,
                Mother = person.MotherId,
                Name = person.Name,
                Sex = (DTO.Sex)person.Sex
            };
        }


        public static PersonData ToDBData(this PersonDTO person)
        {
            return new PersonData
            {
                Age = person.Age,
                Birthday = person.Birthday,
                FatherId = person.Father,
                MotherId = person.Mother,
                Name = person.Name,
                Sex = (DB.Models.Sex)person.Sex,
            };
        }
    }
}
