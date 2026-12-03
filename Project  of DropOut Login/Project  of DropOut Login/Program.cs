using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Project__of_DropOut_Login
{
    // 12/3/2026 updated with a name showing instead of a user's email

    //Current build it includes the updated USER menu and name of the user to appear on the welcome

    internal class User
    {
        // Attributes
        private string email;
        private string id;
        private string pass;
        private string name;

        // Constructor
        public User(string email, string id, string pass, string name)
        {
            this.email = email;
            this.id = id;
            this.pass = pass;
            this.name = name;
        }

        public string Email { get { return email; } }
        public string ID { get { return id; } }
        public string Name { get { return name; } }


        public bool login(string inputEmail, string inputID, string inputPass)
        {
            return inputEmail == email && inputID == id && inputPass == pass;
        }


        public string ToFileLine()
        {
            return email + "|" + id + "|" + pass + "|" + name;
        }

        // Methods
        public void customizeUI()
        {
            Console.WriteLine(name + " is customizing their UI.");
        }

        public void contactSupport()
        {
            Console.WriteLine(name + " (" + id + ") is contacting support.");
        }
    }

    internal class TxtFileReader
    {
        private string filePath;

        public TxtFileReader(string filePath)
        {
            this.filePath = filePath;
        }


        public void CreateIfMissing()
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "");
            }
        }


        public string[] ReadLines()
        {
            return File.ReadAllLines(filePath);
        }


        public void WriteLines(string[] lines)
        {
            File.WriteAllLines(filePath, lines);
        }
    }

    internal class Program
    {
        // Two txt files: one for the users, one for the teachers
        static TxtFileReader usersFile = new TxtFileReader("users.txt");
        static TxtFileReader teachersFile = new TxtFileReader("teachers.txt");

        static List<User> users = new List<User>();
        static List<User> teachers = new List<User>();

        static void Main(string[] args)
        {
            LoadAccounts(usersFile, users);
            LoadAccounts(teachersFile, teachers);

            Console.WriteLine("=== LOGIN ===");

            User loggedIn = null;
            bool isTeacher = false;   // true if the account was found in teachers.txt
            int attempts = 3;

            while (attempts > 0 && loggedIn == null)
            {
                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("ID: ");
                string id = Console.ReadLine();

                Console.Write("Password: ");
                string pass = Console.ReadLine();

                // Check the teachers first
                foreach (User t in teachers)
                {
                    if (t.login(email, id, pass))
                    {
                        loggedIn = t;
                        isTeacher = true;
                    }
                }

                // Then check the users
                if (loggedIn == null)
                {
                    foreach (User u in users)
                    {
                        if (u.login(email, id, pass))
                        {
                            loggedIn = u;
                        }
                    }
                }

                if (loggedIn == null)
                {
                    attempts--;
                    Console.WriteLine("\nInvalid login. Attempts left: " + attempts + "\n");
                }
            }

            if (loggedIn == null)
            {
                Console.WriteLine("Too many failed attempts. Access denied.");
            }
            else
            {
                Console.WriteLine("\nLogin successful! Welcome, " + loggedIn.Name + ".");

                if (isTeacher)
                {
                    TeacherMenu();
                }
                else
                {
                    UserMenu();
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();

            //To be continued
        }


        // user menu
        static void UserMenu()
        {
            string choice = "";

            while (choice != "0")
            {
                Console.WriteLine("\n=== USER MENU ===");
                Console.WriteLine("1. User Preferences");
                Console.WriteLine("2. Calendar");
                Console.WriteLine("3. Grade Calculator");
                Console.WriteLine("4. Task Tracker");
                Console.WriteLine("0. Logout");
                Console.Write("Choose: ");
                choice = Console.ReadLine();

                if (choice == "1")
                {
                    UserPreferences();
                }
                else if (choice == "2")
                {
                    Calendar();
                }
                else if (choice == "3")
                {
                    GradeCalculator();
                }
                else if (choice == "4")
                {
                    TaskTracker();
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Logged out.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }


        static void UserPreferences()
        {
        }

        static void Calendar()
        {
        }

        static void GradeCalculator()
        {
        }

        static void TaskTracker()
        {
        }


        // teacher menu (only Logout for now)
        static void TeacherMenu()
        {
            string choice = "";

            while (choice != "0")
            {
                Console.WriteLine("\n=== TEACHER MENU ===");
                Console.WriteLine("0. Logout");
                Console.Write("Choose: ");
                choice = Console.ReadLine();

                if (choice == "0")
                {
                    Console.WriteLine("Logged out.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }


        // Reads one txt file and fills the given list (email|id|password|name per line)
        static void LoadAccounts(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            string[] lines = file.ReadLines();

            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;

                string[] parts = line.Split('|');   // parts[0] = email, parts[1] = id, parts[2] = password, parts[3] = name

                if (parts.Length == 4)
                {
                    list.Add(new User(parts[0].Trim(), parts[1].Trim(), parts[2].Trim(), parts[3].Trim()));
                }
            }
        }

        // Saves the given list back into its txt file
        static void SaveAccounts(TxtFileReader file, List<User> list)
        {
            string[] lines = new string[list.Count];

            for (int i = 0; i < list.Count; i++)
            {
                lines[i] = list[i].ToFileLine();
            }

            file.WriteLines(lines);
        }
    }
}
