using Microsoft.EntityFrameworkCore;
using SchoolProject.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infarstructure.Data
{
    public class ApplicationDBContext:DbContext 
    {   public ApplicationDBContext()
        {
        }
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
       
       /* protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Add any additional model configurations here
        }
       */

        // Define DbSets for your entities here
        public DbSet<Subjects> subjects { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<StudentSubject> studentSubjects { get; set; }

        public DbSet<DepartmetSubject> departmetSubjects { get; set; }
        public DbSet<Student> students { get; set; }

       
    }
}
