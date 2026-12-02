using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst
{
    public  class Lesson
    {
        public int LessonId { get; set; }
        public   DateOnly Date { get; set; }
        public int SubjectId { get; set; }
        [Required]
        public Subject Subject   { get; set; }
        public TimeOnly StartAt { get; set; }

    }
}
