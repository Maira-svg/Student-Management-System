using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudentManagementSystem
{
    class Student
    {
        public int Roll { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double Marks { get; set; }

        public string Grade
        {
            get
            {
                if (Marks >= 90) return "A+";
                else if (Marks >= 80) return "A";
                else if (Marks >= 70) return "B";
                else if (Marks >= 60) return "C";
                else if (Marks >= 50) return "D";
                else return "F";
            }
        }
    }

    class Program
    {
        static List<Student> students = new List<Student>();
        static string filePath = "students.txt";

        static void Main(string[] args)
        {
            LoadData();
            Login();
        }

        // ================= LOGIN ==================
        static void Login()
        {
            Console.Clear();
            Console.WriteLine("===== ADMIN LOGIN =====");
            Console.Write("Username: ");
            string user = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();

            if (user == "admin" && pass == "123")
            {
                Menu();
            }
            else
            {
                Console.WriteLine("❌ Invalid Login!");
                Console.ReadKey();
                Login();
            }
        }

        // ================= MENU ==================
        static void Menu()
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("===== STUDENT MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display Students");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Update Student");
                Console.WriteLine("5. Delete Student");
                Console.WriteLine("6. Class Average");
                Console.WriteLine("7. Sort by Marks");
                Console.WriteLine("8. Exit");
                Console.Write("Enter choice: ");

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Write("Enter valid number: ");
                }

                switch (choice)
                {
                    case 1: AddStudent(); break;
                    case 2: DisplayStudents(); break;
                    case 3: SearchStudent(); break;
                    case 4: UpdateStudent(); break;
                    case 5: DeleteStudent(); break;
                    case 6: ClassAverage(); break;
                    case 7: SortByMarks(); break;
                    case 8: SaveData(); break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        Console.ReadKey();
                        break;
                }

            } while (choice != 8);
        }

        // ================= ADD ==================
        static void AddStudent()
        {
            Console.Clear();
            Student s = new Student();

            Console.Write("Enter Roll: ");
            while (!int.TryParse(Console.ReadLine(), out int r))
                Console.Write("Enter valid roll: ");
            s.Roll = r;

            Console.Write("Enter Name: ");
            s.Name = Console.ReadLine();

            Console.Write("Enter Age: ");
            while (!int.TryParse(Console.ReadLine(), out int a))
                Console.Write("Enter valid age: ");
            s.Age = a;

            Console.Write("Enter Marks: ");
            while (!double.TryParse(Console.ReadLine(), out double m))
                Console.Write("Enter valid marks: ");
            s.Marks = m;

            students.Add(s);
            SaveData();
            Console.WriteLine("✅ Student Added!");
            Console.ReadKey();
        }

        // ================= DISPLAY ==================
        static void DisplayStudents()
        {
            Console.Clear();
            foreach (var s in students)
            {
                Console.WriteLine($"Roll: {s.Roll}, Name: {s.Name}, Age: {s.Age}, Marks: {s.Marks}, Grade: {s.Grade}");
            }
            Console.ReadKey();
        }

        // ================= SEARCH ==================
        static void SearchStudent()
        {
            Console.Clear();
            Console.Write("Enter Roll to search: ");
            int roll;
            while (!int.TryParse(Console.ReadLine(), out roll))
                Console.Write("Enter valid roll: ");

            var s = students.FirstOrDefault(x => x.Roll == roll);
            if (s != null)
                Console.WriteLine($"Found: {s.Name}, Marks: {s.Marks}, Grade: {s.Grade}");
            else
                Console.WriteLine("❌ Student not found!");

            Console.ReadKey();
        }

        // ================= UPDATE ==================
        static void UpdateStudent()
        {
            Console.Clear();
            Console.Write("Enter Roll to update: ");
            int roll;
            while (!int.TryParse(Console.ReadLine(), out roll))
                Console.Write("Enter valid roll: ");

            var s = students.FirstOrDefault(x => x.Roll == roll);
            if (s != null)
            {
                Console.Write("New Name: ");
                s.Name = Console.ReadLine();

                Console.Write("New Age: ");
                while (!int.TryParse(Console.ReadLine(), out int a))
                    Console.Write("Enter valid age: ");
                s.Age = a;

                Console.Write("New Marks: ");
                while (!double.TryParse(Console.ReadLine(), out double m))
                    Console.Write("Enter valid marks: ");
                s.Marks = m;

                SaveData();
                Console.WriteLine("✅ Updated!");
            }
            else
            {
                Console.WriteLine("❌ Student not found!");
            }
            Console.ReadKey();
        }

        // ================= DELETE ==================
        static void DeleteStudent()
        {
            Console.Clear();
            Console.Write("Enter Roll to delete: ");
            int roll;
            while (!int.TryParse(Console.ReadLine(), out roll))
                Console.Write("Enter valid roll: ");

            var s = students.FirstOrDefault(x => x.Roll == roll);
            if (s != null)
            {
                students.Remove(s);
                SaveData();
                Console.WriteLine("✅ Deleted!");
            }
            else
            {
                Console.WriteLine("❌ Student not found!");
            }
            Console.ReadKey();
        }

        // ================= AVERAGE ==================
        static void ClassAverage()
        {
            Console.Clear();
            if (students.Count > 0)
            {
                double avg = students.Average(x => x.Marks);
                Console.WriteLine("Class Average = " + avg);
            }
            else
                Console.WriteLine("No students!");

            Console.ReadKey();
        }

        // ================= SORT ==================
        static void SortByMarks()
        {
            Console.Clear();
            var sorted = students.OrderByDescending(x => x.Marks);
            foreach (var s in sorted)
            {
                Console.WriteLine($"{s.Name} - {s.Marks} - {s.Grade}");
            }
            Console.ReadKey();
        }

        // ================= FILE ==================
        static void SaveData()
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (var s in students)
                {
                    sw.WriteLine($"{s.Roll},{s.Name},{s.Age},{s.Marks}");
                }
            }
        }

        static void LoadData()
        {
            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                students.Add(new Student
                {
                    Roll = int.Parse(parts[0]),
                    Name = parts[1],
                    Age = int.Parse(parts[2]),
                    Marks = double.Parse(parts[3])
                });
            }
        }
    }
}