using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace DropOut__Alecks_Ver.WIP_
{
    //===============[Abstract Parent Class: User || Child Class: Student and Teacher]============================
    internal class User
    {
        // Attributes
        protected string email;
        protected string pass;
        protected string name;

        // Constructor
        public User(string email, string pass, string name)
        {
            this.email = email;
            this.pass = pass;
            this.name = name;
        }


        public string Email { get { return email; } }
        public string Name { get { return name; } }


        // Methods
        public bool login(string inputEmail, string inputPass)
        {
            return inputEmail == email && inputPass == pass;
        }
        public void customizeUI()
        {
            Console.WriteLine(name + " is customizing their UI.");
        }
        public void contactSupport()
        {
            Console.WriteLine(name + " (" + email + ") is contacting support.");
        }
    }
    internal class Student : User
    {
        private int userPoints;

        // Constructor
        public Student(string email, string pass, string name, int userPoints) : base(email, pass, name)
        {
            this.userPoints = userPoints;
        }
        public int Points { get { return userPoints; } }

        // Sets the user's total points (saved to users.txt by the program)
        public void SetPoints(int points)
        {
            userPoints = points;
        }

        //Saves the Student Acc: email|password|name|userPoints
        public string ToFileLine()
        {
            return email + "|" + pass + "|" + name + "|" + userPoints;
        }

    }
    internal class Teacher : User
    {
        // Constructor
        public Teacher(string email, string pass, string name)
               : base(email, pass, name)
        {
        }

        //Saves the Teacher acc: email|password|name
        public string ToFileLine()
        {
            return "Teacher|" + Email + "|" + pass + "|" + Name;
        }
    }

    //===============[Class responsible for helping handle text files]============================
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
        static List<User> teacher = new List<User>();
        static List<User> student = new List<User>();

        static TxtFileReader studentFile = new TxtFileReader("students.txt");
        static TxtFileReader teacherFile = new TxtFileReader("teachers.txt");

        static void Main(string[] args)
        {
            Login();

        }
        //===============[Methods for each Menu Screen]============================
        static void Login()
        {
            LoadStudents(studentFile, student);
            LoadTeachers(teacherFile, teacher);

            bool running = true;
            while (running)
            {
                User loggedIn = null;
                string role = "";
                int attempts = 3;

                while (attempts > 0 && loggedIn == null)
                {
                    Console.Clear();

                    Console.WriteLine("========= [LOGIN] =========");
                    Console.Write("Email: ");
                    string email = GetValidInput(Console.ReadLine());

                    Console.Write("Password: ");
                    string pass = GetValidInput(Console.ReadLine());

                    // Check the teachers file first
                    foreach (User t in teacher)
                    {
                        if (t.login(email, pass))
                        {
                            loggedIn = t;
                            role = "teacher";
                        }
                    }

                    // Checks the students file
                    foreach (User s in student)
                    {
                        if (s.login(email, pass))
                        {
                            loggedIn = s;
                            role = "student";
                        }
                    }

                    // If no user found login attempts decrease
                    if (loggedIn == null)
                    {
                        attempts--;
                        Console.WriteLine("\nInvalid login. Attempts left: " + attempts + "");
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                }

                ShowLoading();

                if (loggedIn == null)
                {
                    Console.WriteLine("\nAccess Denied: Too many failed attempts");
                    Console.WriteLine("\nTerminating Program. Press any key to exit...");
                    Console.ReadKey();

                    running = false;
                }
                else
                {
                    Console.WriteLine("\nLogin successful! Welcome, " + loggedIn.Name + ".");

                    // Short pause so the welcome message can be read, then the loading starts by itself
                    System.Threading.Thread.Sleep(1500);

                    ShowLoading();

                    if (role == "teacher")
                    {
                        //TeacherMenu();
                    }
                    else
                    {
                        //// Start with a fresh tracker for this user
                        //tracker = new TaskTracker();
                        //nextTaskId = 1;

                        //LoadTasks(loggedIn);
                        //SyncPoints(loggedIn);   // points = points of the finished tasks
                        //UserMenu(loggedIn);
                    }

                    // The menu returned, so the user logged out: short pause, then back to the login
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }

        //===============[Methods for handling text files]============================
        //Loads Studens
        static void LoadStudents(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            string[] lines = file.ReadLines();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length == 4)
                {
                    string email = parts[0].Trim();
                    string pass = parts[1].Trim();
                    string name = parts[2].Trim();

                    if (int.TryParse(parts[3].Trim(), out int points))
                    {
                        list.Add(new Student(email, pass, name, points));
                    }
                }
            }
        }
        //Loads Teachers
        static void LoadTeachers(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            string[] lines = file.ReadLines();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length == 3)
                {
                    string email = parts[0].Trim();
                    string pass = parts[1].Trim();
                    string name = parts[2].Trim();

                    list.Add(new Teacher(email, pass, name));
                }
            }
        }

        static void SaveAccDetails()
        {
            string[] lines = new string[student.Count];

            for (int i = 0; i < student.Count; i++)
            {
                lines[i] = ((Student)student[i]).ToFileLine();
            }

            studentFile.WriteLines(lines);
        }

        //===============[Methods for UI]============================
        static void ShowLoading()
        {
            Console.Clear();
            Console.WriteLine("===========================");
            Console.Write("Loading");

            for (int i = 0; i < 4; i++)
            {
                System.Threading.Thread.Sleep(350);
                Console.Write(".");
            }

            System.Threading.Thread.Sleep(350);
        }

        //===============[Methods for Error handling]============================
        static string GetValidInput(string input)
        {
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input! Press any key to try again...");
                input = Console.ReadLine() ?? "";
            }

            return input.Trim();
        }
    }
       

}
    
