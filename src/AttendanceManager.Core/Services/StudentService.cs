using AttendanceManager.Models;

namespace AttendanceManager.Services;

public class StudentService
{
    private readonly List<Student> _students;

    public StudentService(List<Student> students)
    {
        _students = students;
    }

    public Student? Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        int newId = 1;

        if (_students.Count > 0)
        {
            newId = _students.Max(s => s.Id) + 1;
        }

        var student = new Student
        {
            Id = newId,
            Name = name.Trim()
        };
        _students.Add(student);

        return student;
    }
    
    public List<Student> GetAll()
    {
        return _students.OrderBy(s => s.Id).ToList();
    }

    public Student? FindById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    public bool Rename(int id, string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            return false;
        }

        Student? student = FindById(id);
        if (student == null)
        {
            return false;
        }

        student.Name = newName.Trim();
        return true;
    }

    public bool Remove(int id)
    {
        Student? student = FindById(id);
        if (student == null)
        {
            return false;
        }

        _students.Remove(student);
        return true;
    }
}