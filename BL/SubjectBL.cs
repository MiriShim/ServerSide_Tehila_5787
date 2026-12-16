using DTO;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public  class SubjectBL
    {
        public List<SubjectDTO  > GetAllSubjects()
        {
            BL.SubjectBL bl = new SubjectBL();
            
            //כאן יכולה להופיע לוגיקה עסקית
            
            List<Subject> subjects= new DAL.SubjectDAL().GetAll();

            List<SubjectDTO > resultSubjects= subjects.Select(s=>Convert(s)).ToList();

            return resultSubjects;
        }

        private SubjectDTO Convert(Subject  subject )
        {
            return new SubjectDTO()
            {
                Id = subject.Id,
                Name = subject.Name,
                UnitsCount = subject.Units.Count()
            };
        }

        private Subject Convert(SubjectDTO subject)
        {
            return new Subject ()
            {
                Id = subject.Id,
                Name = subject.Name
            };
        }
    }
}
