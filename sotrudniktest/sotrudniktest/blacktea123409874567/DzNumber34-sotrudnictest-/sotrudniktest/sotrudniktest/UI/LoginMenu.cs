using sotrudniktest.model;
using sotrudniktest.services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sotrudniktest.UI
{
    public class LoginMenu : IMenu
    {
        private readonly List<User> _users;
        private readonly IDataService _dataService;
        private User _currentUser;

        public User CurrentUser => _currentUser;

        public void Show()
        {
            while (_currentUser == null)
            {
                Console.WriteLine("=== emplore tester ===");
                Console.WriteLine("1. sing in");
                Console.WriteLine("2. sing up");
                Console.WriteLine("3. sing in for admin");
                Console.WriteLine("4. exite");

                Console.Write("enter choise");
                string choise = Console.ReadLine();

                switch (choise)
                {
                    case ("1"): Login(); break;
                    case ("2"): Register(); break;
                    case ("3"): AdminLogin(); break;
                    case ("4"): Exit(); break;
                    default: Console.WriteLine("Uncorrect choise"); break;
                }

            }
        }

        private void Login()
        {
            Console.Clear();
            Console.WriteLine("=== sing in ===");

            Console.Write("Login:");
            string login = Console.ReadLine().Trim();

            Console.WriteLine();
            Console.Write("Password:");
            string password = Console.ReadLine();

            _currentUser = _users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (_currentUser != null)
            {
                ShowMessage($"Welcome, {_currentUser.FIO}");
            }
            else
            {
                ShowError("Uncorrect Login or password");
            }

        }

        private void AdminLog()
        {
            Console.Clear();
            Console.WriteLine("Sing in for Admin");

            Console.Write("Login:");
            string login = Console.ReadLine().Trim();

            Console.WriteLine();
            Console.Write("Password:");
            string password = Console.ReadLine();

            if (login == "Admin" && password == "2444666668888888")
            {
                _currentUser = new User
                {
                    Login = "Admin",
                    FIO = "Administrator",
                    Password = "2444666668888888",
                    Position = "Admin system"
                };
                ShowMessage("Sing sa damin");
            }
            else
            {
                ShowError("Uncorrect input");
            }


        }

        private void Register()
        {
            Console.Clear(); Console.WriteLine("=== Register ===");

            var newUser = new User();

            Console.WriteLine("enter login:");

            newUser.Login = Console.ReadLine().Trim();
            if (_users.Any(u => u.Login == newUser.Login))
            {
                ShowError("user with this login already yet");
                return;
            }

            Console.WriteLine("Enter password:");
            newUser.Password = Console.ReadLine().Trim();

            Console.WriteLine("Enter FIO:");
            newUser.FIO = Console.ReadLine().Trim();

            Console.WriteLine("Enter position:");
            newUser.Position = Console.ReadLine().Trim();

            _users.Add(newUser);
            _dataService.SaveUsers(_users);

            ShowMessage("register done");
        }

        private void Exite()
        {
            Environment.Exit(0);
        }

        public void Logout()
        {
            _currentUser = null;
        }


    }
}
