using System.Collections.Generic;

namespace WpfApp14
{
    public enum UserRole
    {
        User,
        Employee
    }

    public class Account
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public int Age { get; set; }
        public UserRole Role { get; set; } = UserRole.User;

        public bool IsEmployee => Role == UserRole.Employee;
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public decimal Price { get; set; }

        public override string ToString() => $"{Title} — {Author} ({Price} ₽)";
    }
}