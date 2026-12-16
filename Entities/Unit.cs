using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public  class Unit
    {
        [Key]
        public int SerNumber { get; set; }
        public string UnitName { get; set; }
        public int  Nessecery { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public ICollection<SubUnit> SubUnits { get; set; }
    }
}
