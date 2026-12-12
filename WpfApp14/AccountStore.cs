using System.Collections.Generic;
using System.Linq;

namespace WpfApp14
{
    public static class AccountStore
    {
        private static readonly List<Account> Accounts = new()
        {
            new Account { Login = "user1",   Password = "user1",    Age = 7,  Role = UserRole.User },
            new Account { Login = "user18",  Password = "user3",    Age = 18, Role = UserRole.User },
            new Account { Login = "Balakin", Password = "777",      Age = 20, Role = UserRole.User },
            new Account { Login = "admin",   Password = "12345678", Age = 30, Role = UserRole.Employee },
            new Account { Login = "papoy",   Password = "papin",    Age = 75, Role = UserRole.Employee }
        };

        public static Account? Find(string login, string password) =>
            Accounts.FirstOrDefault(a => a.Login == login && a.Password == password);

        public static bool Exists(string login) =>
            Accounts.Any(a => a.Login == login);

        public static void Add(Account account) => Accounts.Add(account);
    }
}