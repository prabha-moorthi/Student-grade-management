namespace StudentManagementSystem
{
    public class InvalidStudentException : Exception

    {
        public InvalidStudentException(string message) : base(message)
        {
            
        }
    }
}