using System;

namespace StudentManagementSystem
{
    public class Program
    {

        public static void Main(string[] args)
        {
            StudentService service = new StudentService();
            service.StudentLimitReached += () =>
        {
            Console.WriteLine(" Warning: More than 5 students added!");
        };

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Student Management System ===");
                Console.WriteLine("1. Add student");
                Console.WriteLine("2. Update student");
                Console.WriteLine("3. Delete student");
                Console.WriteLine("4. List all students");
                Console.WriteLine("5. View top scorer");
                Console.WriteLine("6. Department-wise student count");
                Console.WriteLine("7. Get summary (total, average)");
                Console.WriteLine("8. Exit");


                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        service.AddStudent();
                        break;
                    case "2":
                        service.UpdateStudent();
                        break;
                    case "3":
                        service.DeleteStudent();
                        break;
                    case "4":
                        service.ListStudents();
                        break;
                    case "5":
                        service.ViewTopScorer();
                        break;
                    case "6":
                        service.DepartmentWiseCount();
                        break;
                    case "7":
                        service.GetSummary();
                        break;
                    case "8":
                        running = false;
                        break;
                    default:
                        Console.WriteLine(" Invalid choice.");
                        break;
                }
            }
        }


    }
}
