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

    // 번호순 학생 목록 (F-02)
    public List<Student> GetAll()
    {
        return _students.OrderBy(s => s.Id).ToList();
    }

    // 번호로 학생 찾기. 없으면 null
    public Student? FindById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    // 이름 수정 (F-03, R-08). 빈 이름이거나 없는 번호면 false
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

    // 학생 삭제 (F-04). 없는 번호면 false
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