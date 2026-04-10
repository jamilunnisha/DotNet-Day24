using Day24Api.Models;
namespace Day24Api.Services
{
    public class StudentService
    {
        private static List<Student> students = new List<Student>();
        public List<Student> GetAll() => students;
        public Student GetById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }
        public void Add(Student student)
        {
            students.Add(student);
        }
        public void Update(int id, Student updatedStudent)
        {
            var student = GetById(id);
            if (student == null) throw new Exception("Student not found");
            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
        }
        public void Delete(int id)
        {
            var student = GetById(id);
            if (student == null) throw new Exception("Student not found");
            students.Remove(student);
        }
    }
}