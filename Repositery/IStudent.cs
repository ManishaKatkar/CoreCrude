using CoreCrude.Models;

namespace CoreCrude.Repositery
{
    public interface IStudent
    {
        IEnumerable<Student> Get();
        //Task<Student> GetByIdAsync(int id);

        Student GetByID(int id);
        Student update(int id,Student student);
        Student Add(Student student);

    }
}
