using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bayubay
{
    public static class DataHelper
    {
        private static string filePath = "C:\\Users\\Jay-R\\source\\repos\\StudentRegistration\\StudentRegistration\\students.txt";

        public static void SaveStudent(User student)
        {
            List<User> students = LoadStudents();
            students.Add(student);

            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }

        public static void UpdateStudent(User updatedStudent, int index)
        {
            List<User> students = LoadStudents();

            if (index >= 0 && index < students.Count)
            {
                students[index] = updatedStudent;

                string json = JsonSerializer.Serialize(students, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, json);
            }
        }

        public static List<User> LoadStudents()
        {
            if (!File.Exists(filePath))
                return new List<User>();

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<User>();

            try
            {
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }
    }
}