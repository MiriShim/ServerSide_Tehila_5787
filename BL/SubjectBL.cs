using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public  class SubjectBL
    {
        public List<SubjectBL > GetAllSubjects()
        {
            BL.SubjectBL bl = new SubjectBL();
            
            //כאן יכולה להופיע לוגיקה עסקית
            
            return bl.GetAllSubjects(); 
        }
    }
}
