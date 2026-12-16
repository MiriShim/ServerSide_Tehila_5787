using AutoMapper;
using DAL;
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

            var config = new MapperConfiguration(cfg =>
            {
                //cfg.CreateMap<Subject, SubjectDTO>();
                //cfg.CreateMap<SubjectDTO, Subject>();

                cfg.CreateMap<Subject, SubjectDTO>().ReverseMap();
                
            });

            IMapper mapper = config.CreateMapper();

             

            BL.SubjectBL bl = new SubjectBL();
            
            //כאן יכולה להופיע לוגיקה עסקית
            
            List<Subject> subjects= new DAL.SubjectDAL().GetAll();

            List<SubjectDTO > resultSubjects= subjects.Select(s=>mapper.Map<SubjectDTO >(s)).ToList();

            return resultSubjects;
        }

        public bool AddNewSubject(SubjectDTO subject)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Subject, SubjectDTO>()
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Name)) 
                .ForMember(dest => dest.UnitsCount, opt => opt.MapFrom(src => src.Units.Count())) 
                .ReverseMap()
                .ForMember(de=>de.Name , op=>op.MapFrom (a=>a.SubjectName ))
                 ;
            });
            IMapper mapper=config.CreateMapper();

            Subject s = mapper.Map<Subject>(subject);

            return new DAL.SubjectDAL().AddNew(s);
        }

        //private SubjectDTO Convert(Subject  subject )
        //{
        //    return new SubjectDTO()
        //    {
        //        Id = subject.Id,
        //        Name = subject.Name,
        //        UnitsCount = subject.Units.Count()
        //    };
        //}

        //private Subject Convert(SubjectDTO subject)
        //{
        //    return new Subject ()
        //    {
        //        Id = subject.Id,
        //        Name = subject.Name
        //    };
        //}
    }
}
