using AutoMapper;
using SchoolProject.Core.Features.Students.Queries.Results;
using SchoolProject.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Core.Mapping.Studen
{
    public partial class StudenProfile 
    {
        public void GetStudentListMapping() 
        {   CreateMap<Student, GetStudentListResponse>()
                .ForMember(des=>des.DepartmentName, opt=>opt.MapFrom(sor=>sor.Department.DName));
        }
    }
}
