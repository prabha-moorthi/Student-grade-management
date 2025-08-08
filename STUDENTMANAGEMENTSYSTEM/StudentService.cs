using System;
using System.Collections.Generic;
using System.Linq;
namespace StudentManagementSystem
{
    public class StudentService
    {
        private List<StudentInfo> students = new List<StudentInfo>();

        public delegate void StudentCountHandler();
        public event StudentCountHandler StudentLimitReached;
        
         public void AddStudent()
        {
            try
            {
                StudentInfo stu = new StudentInfo();

                Console.Write("Enter ID: ");
                stu.StudentId = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                stu.StudentName = Console.ReadLine();

                Console.Write("Enter Age: ");
                stu.StudentAge = int.Parse(Console.ReadLine());
                if (stu.StudentAge <= 0)
                    throw new InvalidStudentException("Age must be positive.");

                Console.Write("Enter Department: ");
                stu.StudentDepartment = Console.ReadLine();

                Console.Write("Enter Marks: ");
                stu.StudentMarks = double.Parse(Console.ReadLine());
                if (stu.StudentMarks < 0 || stu.StudentMarks > 100)
                    throw new InvalidStudentException("Marks must be between 0 and 100.");

                Console.Write("Enter Level (Beginner, Intermediate, Advanced): ");
                stu.StudentLevel = (Level)Enum.Parse(typeof(Level), Console.ReadLine(), true);

                Console.Write("Enter Street: ");
                stu.StudentAddress.Street = Console.ReadLine();
                Console.Write("Enter City: ");
                stu.StudentAddress.City = Console.ReadLine();

                students.Add(stu);
                Console.WriteLine(" Student added.");

                if (students.Count > 5)
                {
                    StudentLimitReached?.Invoke();
                }
            }
            catch (InvalidStudentException ex)
            {
                Console.WriteLine($" Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Unexpected Error: {ex.Message}");
            }
        }
        public void UpdateStudent()
        {
            Console.Write("Enter Student ID to update: ");
            int id = int.Parse(Console.ReadLine());

            var student = students.FirstOrDefault(stu => stu.StudentId == id);
            if (student.StudentId == 0)
            {
                Console.WriteLine(" Student not found.");
                return;
            }

            Console.Write("Enter new Name: ");
            student.StudentName = Console.ReadLine();

            Console.Write("Enter new Marks: ");
            student.StudentMarks = double.Parse(Console.ReadLine());

            Console.WriteLine(" Student updated.");
        }
        public void DeleteStudent()
        {
            Console.Write("Enter Student ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            var student = students.FirstOrDefault(stu => stu.StudentId == id);
            if (student.StudentId != 0)
            {
                students.Remove(student);
                Console.WriteLine(" Student deleted.");
            }
            else
            {
                Console.WriteLine(" Student not found.");
            }
        }
        public void ListStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine(" No students found.");
                return;
            }

            foreach (var item in students)
            {
                Console.WriteLine($"StudentID: {item.StudentId}, StudentName: {item.StudentName}, StudentAge: {item.StudentAge}, StudentDept: {item.StudentDepartment}, StudentMarks: {item.StudentMarks}, StudentLevel: {item.StudentLevel}, StudentAddress: {item.StudentAddress}");
            }
        }
        public void ViewTopScorer()
        {
            if (students.Count == 0)
            {
                Console.WriteLine(" No students available.");
                return;
            }

            var topper = students.OrderByDescending(stu => stu.StudentMarks).First();
            Console.WriteLine($" Top Scorer: {topper.StudentName} with {topper.StudentMarks} marks.");
        }
        public void DepartmentWiseCount()
        {
            if (students.Count == 0)
            {
                Console.WriteLine(" No students available.");
                return;
            }

            var group = students.GroupBy(stu => stu.StudentDepartment);
            foreach (var Collect in group)
            {
                Console.WriteLine($"{Collect.Key}: {Collect.Count()} student(s  )");
            }
        }
        public void GetSummary()
        {
            if (students.Count == 0)
            {
                Console.WriteLine(" No students available.");
                return;
            }

            var summary = GetMarksSummary();
            Console.WriteLine($"Total Students: {summary.total}, Average Marks: {summary.average:F2}");
        }
         private (int total, double average) GetMarksSummary()
        {
        int total = students.Count;
        double average = students.Average(stu => stu.StudentMarks);
        return (total, average);
        }
    }
}