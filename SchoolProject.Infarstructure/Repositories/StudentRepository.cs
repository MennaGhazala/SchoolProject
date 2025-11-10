using Microsoft.EntityFrameworkCore;
using SchoolProject.Data.Entities;
using SchoolProject.Infarstructure.Abstracts;
using SchoolProject.Infarstructure.Data;
using SchoolProject.Infarstructure.InfarstructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infarstructure.Repositories
{
    public class StudentRepository : GenericRepositoryAsync<Student> ,IStudentRepository 
    {
        private readonly DbSet<Student> _students;

        public StudentRepository(ApplicationDBContext dBContext) :base(dBContext) 
        {
           _students=dBContext.Set<Student>();
        }
        public async Task<List<Student>> GetStudentsListAsync()
        {
            return await _students.Include(s => s.Department).ToListAsync();
        }

        

        
    }
}
