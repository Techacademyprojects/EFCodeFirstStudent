using System;

namespace EFCodeFirstStudent
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new StudentContext())
            {
                var student = new Student
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Age = 20
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student saved to database!");
            }

            Console.ReadLine();
        }
    }
}using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
    }
}
