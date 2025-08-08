
namespace StudentManagementSystem

{
    public struct Address
    {
        public string Street;
        public string City;
        public override string ToString() => $"{Street},{City}";
    }
}