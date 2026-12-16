using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    internal class UnitDTO
    {
        public int Id { get; set; }
        public string UnitName { get; set; }
        public int Nessecery { get; set; }

        public int SubjectId { get; set; }
        public string  SubjectName { get; set; }

         
    }
}
