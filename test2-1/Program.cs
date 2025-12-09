
using System.Globalization;

namespace test2_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            School school = new School();
            school.Load("zadani3.json");
            school.Sort();
            foreach (Birthday birthday in school.GetStudents())
            {
                if (birthday.Date.Year > 2027) { break; }
                Console.WriteLine($"{birthday.Date}: {birthday.Student.Name}");
            }
            school.Save("students.bin");
        }
    }
}
