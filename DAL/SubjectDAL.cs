using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public  class SubjectDAL : ICRUD<Subject >
    {
        public bool AddNew(Subject entity)
        {
            try
            {
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                sylabusDBContext.Subjects.Add(entity);
                return sylabusDBContext.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                var obj = sylabusDBContext.Subjects.Find(id);
                if (obj == null)
                    return false;

                sylabusDBContext.Subjects.Remove(obj);
                return sylabusDBContext.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Subject> GetAll()
        {
            
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                var list = sylabusDBContext.Subjects.ToList();
                return list;
            
        }

        public Subject GetById(int id)
        {
            using SylabusDBContext sylabusDBContext = new SylabusDBContext();
            var obj = sylabusDBContext.Subjects.Find(id) ;
            return obj;
        }

      
           
        public bool Update(Subject newEntity)
        {
            try
            {
                using SylabusDBContext sylabusDBContext = new SylabusDBContext();
                var existing = sylabusDBContext.Subjects.Find(newEntity.Id);
                if (existing == null)
                    return false;

                sylabusDBContext.Entry(existing).CurrentValues.SetValues(newEntity);
                return sylabusDBContext.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
