using SchoolProject.Data.Entities;
using SchoolProject.Infarstructure.InfarstructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infarstructure.Abstracts
{
    public interface IStudentRepository : IGenericRepositoryAsync<Student>
    {
        public Task<List<Student>> GetStudentsListAsync();

       // public Task<Student> GetStudentByIdAsync(int id);
       // public Task<Student> AddStudentAsync(Student student);

    }
}
