using CoreCrude.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;

namespace CoreCrude.Repositery
{
    public class StudentDetails:IStudent
    {
        private readonly EFStudentContext _dbcontext;
        public StudentDetails(EFStudentContext dBcontext)
        {
            _dbcontext = dBcontext;
        }
        public IEnumerable<Student> Get()
        {
            return _dbcontext.Students.ToList();

        }


        public Student GetByID(int id)
        {
            return _dbcontext.Students.FirstOrDefault(d => d.Id == id);


        }
      public Student update(int id,Student student) 
            {
               var obj= _dbcontext.Students.FirstOrDefault(d => d.Id == id);
                obj.Name=student.Name;
                obj.Adress=student.Adress;
                obj.Marks=student.Marks;
                _dbcontext.SaveChanges();
                return obj;
            }
        public Student Add(Student student)
        {
            _dbcontext.Add(student);
            _dbcontext.SaveChanges();
            return student;
        }
    }
}