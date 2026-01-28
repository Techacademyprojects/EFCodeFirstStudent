using System.Data.Entity;

namespace EFCodeFirstStudent
{
    public class StudentContext : DbContext
    {
        public StudentContext() : base("StudentDbConnection")
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class StudentsContext
    {
    }
}
