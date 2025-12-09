using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace test2_1
{
    public class School
    {
        private List<Student> _students = new List<Student>();

        public void Load(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<JsonData>(jsonString);


            if (data == null || data.Students == null || data.Classes == null)
            {
                throw new Exception("Invalid JSON data.");
            }

            var classMap = data.Classes.Where(c => c.classId != null && c.ClassName != null).ToDictionary(c => c.classId, c => c.ClassName);

            foreach (var js in data.Students)
            {
                classMap.TryGetValue(js.classId, out string? className);

                var student = new Student
                {
                    Name = js.Name,
                    DateOfBirth = new DateTime(1, js.BirthMonth, js.BirthDay),
                    Class = className
                };

                _students.Add(student);
            }
        }

        public void Sort()
        {
            _students.Sort(new StudentComparer());
        }

        public IEnumerable<Birthday> GetStudents()
        {
            _students.Sort(new StudentComparer());

            int currentYear = DateTime.Now.Year;

            while (true)
            {
                foreach (var student in _students)
                {
                    DateOnly? birthdayDate = null;
                    bool dateIsValid = false;

                    try
                    {
                        birthdayDate = new DateOnly(currentYear, student.DateOfBirth.Month, student.DateOfBirth.Day);
                        dateIsValid = true;
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        // Invalid date (e.g., February 29 on a non-leap year), skip this student for the current year
                    }
                    if (dateIsValid)
                    {
                        yield return new Birthday(birthdayDate.Value, student);
                    }
                }
                currentYear++;
            }
        }

        public void Save(string filePath)
        {
            using (var fs = new FileStream(filePath, FileMode.Create))
            using (var writer = new BinaryWriter(fs))
            {
                writer.Write(_students.Count);

                foreach (var student in _students)
                {
                    writer.Write(student.Name);

                    bool hasClassName = student.Class != null;
                    writer.Write(hasClassName);

                    if (hasClassName)
                    {
                        writer.Write(student.Class!);
                    }
                    writer.Write(student.DateOfBirth.Month);
                    writer.Write(student.DateOfBirth.Day);
                }
            }
        }


    }
}
