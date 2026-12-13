using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace DropOut__Alecks_ver__PATCH_2._0
{
    //===============[Abstract Parent Class: User || Child Class: Student and Teacher]============================
    internal class User
    {
        protected string email;
        protected string pass;
        protected string name;

        public User(string email, string pass, string name)
        {
            this.email = email;
            this.pass = pass;
            this.name = name;
        }

        public string Email { get { return email; } }
        public string Name { get { return name; } }

        public bool login(string inputEmail, string inputPass)
        {
            return inputEmail == email && inputPass == pass;
        }

        public void contactSupport()
        {
            Console.WriteLine("Support Hotline: +1 202-555-0110");
            Console.WriteLine("Email: Southvillehelpdesk@sgen.edu.ph");
        }

        public void contactCAPS()
        {
            Console.WriteLine("CAPS COLLEGE");
            Console.WriteLine("Support Hotline: +63 917-555-0142");
            Console.WriteLine("Email: capscollege@southville.edu.ph");
            Console.WriteLine("CAPS COLLEGE");
        }
    }
    internal class Student : User
    {
        private int userPoints;

        public Student(string email, string pass,
            string name, int userPoints)
            : base(email, pass, name)
        {
            this.userPoints = userPoints;
        }

        public int Points
        {
            get { return userPoints; }
        }

        public void SyncPoints(int points)
        {
            userPoints = points;
        }

        public string ToFileLine()
        {
            return email + "|" + pass + "|" +
                name + "|" + userPoints;
        }
    }
    internal class Teacher : User
    {
        public List<string> AssignedSubjects { get; private set; }

        public Teacher(string email, string pass,
            string name, List<string> assignedSubjects)
            : base(email, pass, name)
        {
            AssignedSubjects = assignedSubjects;
        }

        public bool TeachesSubject(string code)
        {
            return AssignedSubjects.Any(s =>
                s.Equals(code,
                    StringComparison.OrdinalIgnoreCase));
        }

        public string ToFileLine()
        {
            return Email + "|" + pass + "|" +
                Name + "|" + string.Join(",", AssignedSubjects);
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
            CreateIfMissing();
            return File.ReadAllLines(filePath);
        }

        public void WriteLines(string[] lines)
        {
            CreateIfMissing();
            File.WriteAllLines(filePath, lines);
        }
    }

    //===============[Classes for the functions of the program]============================
    internal class Subject
    {
        public string CourseCode { get; private set; }
        public string Name { get; private set; }
        public string TeacherName { get; private set; }

        public Subject(string courseCode,
            string name, string teacherName)
        {
            CourseCode = courseCode;
            Name = name;
            TeacherName = teacherName;
        }
    }
    internal class AttendanceRecord
    {
        public string StudentEmail { get; private set; }
        public int EventId { get; private set; }
        public string SubjectCode { get; private set; }
        public DateTime OccurrenceDate { get; private set; }

        public string Status { get; private set; }
        public string VerificationStatus { get; private set; }

        public AttendanceRecord(
            string studentEmail,
            int eventId,
            string subjectCode,
            DateTime occurrenceDate,
            string status,
            string verificationStatus = "Pending")
        {
            StudentEmail = studentEmail;
            EventId = eventId;
            SubjectCode = subjectCode;
            OccurrenceDate = occurrenceDate.Date;
            Status = status;
            VerificationStatus = verificationStatus;
        }

        public void Verify(string status)
        {
            Status = status;
            VerificationStatus = "Verified";
        }

        public void Reject()
        {
            Status = "Not Attended";
            VerificationStatus = "Rejected";
        }
    }

    //===============[Classes for the Task Tracker]============================
    internal class TaskItem
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public DateTime Deadline { get; private set; }
        public string SubjectCode { get; private set; }
        public int Points { get; private set; }
        public bool IsCompleted { get; private set; }

        public TaskItem(int id, string title,
            DateTime deadline, string subjectCode,
            int points, bool completed = false)
        {
            Id = id;
            Title = title;
            Deadline = deadline;
            SubjectCode = subjectCode;
            Points = points;
            IsCompleted = completed;
        }

        public void MarkComplete()
        {
            IsCompleted = true;
        }

        public bool IsOverdue()
        {
            return !IsCompleted && Deadline < DateTime.Now;
        }
    }
    internal class TaskTracker
    {
        private List<Subject> subjects = new List<Subject>();
        private List<TaskItem> tasks = new List<TaskItem>();

        private int nextId = 1;

        public List<Subject> GetSubjects()
        {
            return subjects;
        }

        public List<TaskItem> GetTasks()
        {
            return tasks.OrderBy(t => t.Deadline).ToList();
        }

        public void AddSubject(Subject subject)
        {
            if (FindSubject(subject.CourseCode) == null)
                subjects.Add(subject);
        }

        public Subject FindSubject(string code)
        {
            return subjects.FirstOrDefault(s =>
                s.CourseCode.Equals(code,
                    StringComparison.OrdinalIgnoreCase));
        }

        public void AddTask(string title, DateTime deadline,
            string subjectCode, int points)
        {
            tasks.Add(new TaskItem(nextId++, title,
                deadline, subjectCode, points));
        }

        public TaskItem FindTask(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public List<TaskItem> GetTasksBySubject(string code)
        {
            return tasks.Where(t =>
                t.SubjectCode.Equals(code,
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Deadline).ToList();
        }

        public List<TaskItem> GetTasksOn(DateTime date)
        {
            return tasks.Where(t =>
                t.Deadline.Date == date.Date)
                .OrderBy(t => t.Deadline).ToList();
        }

        public List<TaskItem> GetDueTasks()
        {
            return tasks.Where(t => !t.IsCompleted).ToList();
        }

        public List<TaskItem> GetCompletedTasks()
        {
            return tasks.Where(t => t.IsCompleted).ToList();
        }

        public void CompleteTask(int id)
        {
            TaskItem task = FindTask(id);

            if (task != null)
                task.MarkComplete();
        }

        public int CalculatePoints()
        {
            return tasks.Where(t => t.IsCompleted)
                .Sum(t => t.Points);
        }

        public double CalculateProgress()
        {
            if (tasks.Count == 0)
                return 0;

            return (double)GetCompletedTasks().Count /
                tasks.Count * 100;
        }

        public void LoadSubject(Subject subject)
        {
            AddSubject(subject);
        }

        public void LoadTask(TaskItem task)
        {
            if (FindTask(task.Id) == null)
                tasks.Add(task);

            if (task.Id >= nextId)
                nextId = task.Id + 1;
        }
    }

    //===============[Classes for the Calendar]============================
    internal class CalendarEvent
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public DateTime StartDate { get; private set; }
        public string Time { get; private set; }
        public string SubjectCode { get; private set; }
        public string Recurrence { get; private set; }
        public DateTime EndDate { get; private set; }

        public CalendarEvent(int id, string title,
            DateTime startDate, string time,
            string subjectCode, string recurrence,
            DateTime endDate)
        {
            Id = id;

            UpdateEvent(title, startDate, time,
                subjectCode, recurrence, endDate);
        }

        public void UpdateEvent(string title,
            DateTime startDate, string time,
            string subjectCode, string recurrence,
            DateTime endDate)
        {
            Title = title;
            StartDate = startDate.Date;
            Time = time;
            SubjectCode = subjectCode;
            Recurrence = recurrence;
            EndDate = endDate.Date;
        }

        public bool OccursOn(DateTime date)
        {
            date = date.Date;

            if (date < StartDate || date > EndDate)
                return false;

            switch (Recurrence)
            {
                case "None":
                    return date == StartDate;

                case "Daily":
                    return true;

                case "Weekly":
                    return (date - StartDate).Days % 7 == 0;

                case "Monthly":
                    return date.Day == StartDate.Day;

                case "Yearly":
                    return date.Month == StartDate.Month &&
                        date.Day == StartDate.Day;

                default:
                    return false;
            }
        }
    }
    internal class CalendarManager
    {
        private List<CalendarEvent> events =
            new List<CalendarEvent>();

        private int nextEventId = 1;

        public int GetNextEventId()
        {
            return nextEventId++;
        }

        public void AddEvent(CalendarEvent newEvent)
        {
            if (newEvent == null)
                return;

            if (FindEvent(newEvent.Id) != null)
                return;

            events.Add(newEvent);

            if (newEvent.Id >= nextEventId)
                nextEventId = newEvent.Id + 1;
        }

        public List<CalendarEvent> GetAllEvents()
        {
            return events.OrderBy(e => e.StartDate)
                .ThenBy(e => e.Time).ToList();
        }

        public List<CalendarEvent> GetEventsOn(DateTime date)
        {
            return events.Where(e => e.OccursOn(date))
                .OrderBy(e => e.Time).ToList();
        }

        public List<CalendarEvent> GetEventsBetween(
            DateTime startDate, DateTime endDate)
        {
            List<CalendarEvent> result =
                new List<CalendarEvent>();

            for (DateTime date = startDate.Date;
                date <= endDate.Date;
                date = date.AddDays(1))
            {
                result.AddRange(GetEventsOn(date));
            }

            return result;
        }

        public bool HasEvents(DateTime date)
        {
            return events.Any(e => e.OccursOn(date));
        }

        public CalendarEvent FindEvent(int id)
        {
            return events.FirstOrDefault(e => e.Id == id);
        }

        public bool UpdateEvent(int id, string title,
            DateTime startDate, string time,
            string subjectCode, string recurrence,
            DateTime endDate)
        {
            CalendarEvent selected = FindEvent(id);

            if (selected == null)
                return false;

            selected.UpdateEvent(title, startDate, time,
                subjectCode, recurrence, endDate);

            return true;
        }

        public bool DeleteEvent(int id)
        {
            CalendarEvent selected = FindEvent(id);

            if (selected == null)
                return false;

            events.Remove(selected);
            return true;
        }

        public int TotalEvents
        {
            get { return events.Count; }
        }
    }

    //===============[Classes for the Acheivements]============================
    internal class Achievement
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public int RequiredPoints { get; private set; }

        public Achievement(string name, string description,
            int requiredPoints)
        {
            Name = name;
            Description = description;
            RequiredPoints = requiredPoints;
        }

        public bool IsUnlocked(int studentPoints)
        {
            return studentPoints >= RequiredPoints;
        }
    }
    internal class AchievementManager
    {
        private List<Achievement> achievements =
            new List<Achievement>();

        public AchievementManager()
        {
            achievements.Add(new Achievement(
                "First Steps",
                "Earn your first 1 point.",
                1));

            achievements.Add(new Achievement(
                "Rising Star",
                "Earn 10 points.",
                10));

            achievements.Add(new Achievement(
                "Dedicated Learner",
                "Earn 20 points.",
                20));

            achievements.Add(new Achievement(
                "Academic Achiever",
                "Earn 50 points.",
                50));

            achievements.Add(new Achievement(
                "Outstanding Student",
                "Earn 75 points.",
                75));

            achievements.Add(new Achievement(
                "Legendary Scholar",
                "Earn 100 points.",
                100));
        }

        public List<Achievement> GetAllAchievements()
        {
            return achievements;
        }

        public List<Achievement> GetUnlockedAchievements(int points)
        {
            return achievements
                .Where(a => a.IsUnlocked(points))
                .ToList();
        }

        public List<Achievement> GetLockedAchievements(int points)
        {
            return achievements
                .Where(a => !a.IsUnlocked(points))
                .ToList();
        }

        public int GetNextMilestone(int points)
        {
            Achievement next = achievements
                .FirstOrDefault(a => a.RequiredPoints > points);

            return next != null ? next.RequiredPoints : 0;
        }

        public double GetProgressToNextAchievement(int points)
        {
            Achievement next = achievements
                .FirstOrDefault(a => a.RequiredPoints > points);

            if (next == null)
                return 100;

            Achievement previous = achievements
                .LastOrDefault(a => a.RequiredPoints <= points);

            int previousPoints = previous != null
                ? previous.RequiredPoints
                : 0;

            return (double)(points - previousPoints) /
                (next.RequiredPoints - previousPoints) * 100;
        }
    }

    //===============[Classes for Grade Calculator]============================
    internal class GradeComponent
    {
        public string SubjectCode { get; private set; }
        public string ComponentName { get; private set; }
        public double Grade { get; private set; }
        public double Weight { get; private set; }

        public GradeComponent(string subjectCode,
            string componentName, double grade, double weight)
        {
            SubjectCode = subjectCode;
            ComponentName = componentName;
            Grade = grade;
            Weight = weight;
        }

        public void UpdateGrade(double grade)
        {
            Grade = grade;
        }

        public void UpdateWeight(double weight)
        {
            Weight = weight;
        }
    }
    internal class GradeCalculator
    {
        private List<GradeComponent> components =
            new List<GradeComponent>();

        public List<GradeComponent> GetComponents()
        {
            return components;
        }

        public List<GradeComponent> GetComponentsBySubject(
            string subjectCode)
        {
            return components
                .Where(c => c.SubjectCode.Equals(
                    subjectCode,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void AddComponent(GradeComponent component)
        {
            if (component != null)
                components.Add(component);
        }

        public GradeComponent FindComponent(
            string subjectCode, string componentName)
        {
            return components.FirstOrDefault(c =>
                c.SubjectCode.Equals(subjectCode,
                    StringComparison.OrdinalIgnoreCase) &&
                c.ComponentName.Equals(componentName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public void RemoveComponent(GradeComponent component)
        {
            components.Remove(component);
        }

        public void Clear()
        {
            components.Clear();
        }
    }


    //===============[Program]============================
    internal class Program
    {
        static List<User> teacher = new List<User>();
        static List<User> student = new List<User>();

        static TxtFileReader studentFile =
            new TxtFileReader("students.txt");
        static TxtFileReader teacherFile =
            new TxtFileReader("teachers.txt");
        static TxtFileReader tasksFile =
            new TxtFileReader("tasks.txt");
        static TxtFileReader calendarFile =
            new TxtFileReader("calendarEvents.txt");
        static TxtFileReader attendanceFile =
            new TxtFileReader("calendarAttendance.txt");

        static GradeCalculator gradeCalculator =
            new GradeCalculator();
        static TaskTracker tracker = new TaskTracker();
        static CalendarManager calendarManager =
            new CalendarManager();
        static List<AttendanceRecord> attendanceRecords =
            new List<AttendanceRecord>();
        static AchievementManager achievementManager =
            new AchievementManager();

        //===============[Main]============================
        static void Main(string[] args)
        {
            studentFile.CreateIfMissing();
            teacherFile.CreateIfMissing();
            tasksFile.CreateIfMissing();
            calendarFile.CreateIfMissing();
            attendanceFile.CreateIfMissing();

            Login();
        }
        
        //===============[Menus]============================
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

                    Console.WriteLine("========= LOGIN =========");

                    Console.Write("Email: ");
                    string email = GetValidInput(Console.ReadLine());

                    Console.Write("Password: ");
                    string pass = GetValidInput(Console.ReadLine());

                    foreach (User t in teacher)
                    {
                        if (t.login(email, pass))
                        {
                            loggedIn = t;
                            role = "teacher";
                            break;
                        }
                    }

                    if (loggedIn == null)
                    {
                        foreach (User s in student)
                        {
                            if (s.login(email, pass))
                            {
                                loggedIn = s;
                                role = "student";
                                break;
                            }
                        }
                    }

                    if (loggedIn == null)
                    {
                        attempts--;

                        Console.WriteLine(
                            "\nInvalid login. Attempts left: " + attempts);

                        Pause();
                    }
                }

                if (loggedIn == null)
                {
                    Console.WriteLine(
                        "Access denied: Too many failed attempts.");

                    running = false;
                    continue;
                }

                Console.WriteLine(
                    "\nWelcome, " + loggedIn.Name + "!");

                if (role == "teacher")
                {
                    Teacher teacherUser = (Teacher)loggedIn;

                    // Teachers do not load student calendars.
                    TeacherMenu(teacherUser);
                }
                else
                {
                    Student studentUser = (Student)loggedIn;

                    // Reset student-specific data.
                    tracker = new TaskTracker();
                    calendarManager = new CalendarManager();

                    // Load only this student's information.
                    LoadTasks(studentUser);
                    LoadCalendarEvents(studentUser);

                    SyncPoints(studentUser);

                    StudentMenu(studentUser);

                    // Save only this student's information.
                    SaveTasks(studentUser);
                    SaveCalendarEvents(studentUser);
                }
            }
        }

        //===============[Student Menus]============================
        static void StudentMenu(Student user)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("          STUDENT MENU");
                Console.WriteLine("==================================");

                Console.WriteLine("Welcome, " + user.Name);
                Console.WriteLine("Points: " + user.Points);

                ShowProgressBar();

                Console.WriteLine("----------------------------------");

                Console.WriteLine("[1] View Dashboard");
                Console.WriteLine("[2] Manage Subjects");
                Console.WriteLine("[3] View Tasks");
                Console.WriteLine("[4] Add Task");
                Console.WriteLine("[5] Complete Task");
                Console.WriteLine("[6] View Calendar");
                Console.WriteLine("[7] Submit Attendance");
                Console.WriteLine("[8] Grade Calculator");
                Console.WriteLine("[9] View Achievements");
                Console.WriteLine("[10] Contact CAPS");
                Console.WriteLine("[11] Contact Support");
                Console.WriteLine("[X] Log Out");


                Console.WriteLine("==================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice.ToUpper())
                {
                    case "1":
                        ViewDashboard(user);
                        break;

                    case "2":
                        ManageSubjects();
                        break;

                    case "3":
                        ViewTasks();
                        break;

                    case "4":
                        AddTask();
                        break;

                    case "5":
                        CompleteTask(user);
                        break;

                    case "6":
                        ViewCalendar(user);
                        break;

                    case "7":
                        SubmitAttendance(user);
                        break;

                    case "8":
                        GradeCalculatorMenu(user);
                        break;

                    case "9":
                        ViewAchievements(user);
                        break;

                    case "10":
                        user.contactCAPS();
                        break;

                    case "11":
                        user.contactSupport();
                        break;

                    case "X":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }
        static void ViewDashboard(Student user)
        {
            Console.Clear();

            Console.WriteLine("========== STUDENT DASHBOARD ==========");

            Console.WriteLine("Name: " + user.Name);
            Console.WriteLine("Email: " + user.Email);
            Console.WriteLine("Points: " + user.Points);

            Console.WriteLine("Total Tasks: " +
                tracker.GetTasks().Count);

            Console.WriteLine("Completed Tasks: " +
                tracker.GetCompletedTasks().Count);

            Console.WriteLine("Pending Tasks: " +
                tracker.GetDueTasks().Count);

            Console.WriteLine("Progress: " +
                tracker.CalculateProgress().ToString("0.00") + "%");

            List<Achievement> unlocked = achievementManager.GetUnlockedAchievements(user.Points);

            Console.WriteLine("Unlocked Achievements: " +
                unlocked.Count + "/" +
                achievementManager.GetAllAchievements().Count);

            int nextMilestone =
                achievementManager.GetNextMilestone(user.Points);

            if (nextMilestone > 0)
            {
                Console.WriteLine("Next Achievement: " +
                    nextMilestone + " points");

                Console.WriteLine("Points Needed: " +
                    (nextMilestone - user.Points));
            }
            else
            {
                Console.WriteLine("All Achievements Unlocked!");
            }

            Pause();
        }
        static void ManageSubjects()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== SUBJECTS ==========");
                Console.WriteLine("[1] View Subjects");
                Console.WriteLine("[2] Add Subject");
                Console.WriteLine("[3] Back");

                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        Console.WriteLine("\n--- Enrolled Subjects ---");

                        if (tracker.GetSubjects().Count == 0)
                            Console.WriteLine("No subjects found.");

                        foreach (Subject s in tracker.GetSubjects())
                        {
                            Console.WriteLine(
                                s.CourseCode + " - " + s.Name +
                                " | Teacher: " + s.TeacherName);
                        }

                        Pause();
                        break;

                    case "2":

                        Console.Write("Course Code: ");
                        string code = GetValidInput(Console.ReadLine());

                        if (tracker.FindSubject(code) != null)
                        {
                            Console.WriteLine("Subject already exists!");
                            Pause();
                            break;
                        }

                        Console.Write("Subject Name: ");
                        string name = GetValidInput(Console.ReadLine());

                        Console.Write("Teacher Name: ");
                        string teacherName =
                            GetValidInput(Console.ReadLine());

                        tracker.AddSubject(
                            new Subject(code, name, teacherName));

                        Console.WriteLine("Subject added successfully!");

                        Pause();
                        break;

                    case "3":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }
        static void ViewTasks()
        {
            Console.Clear();

            Console.WriteLine("========== MY TASKS ==========");

            ShowProgressBar();

            List<TaskItem> tasks = tracker.GetTasks();

            if (tasks.Count == 0)
                Console.WriteLine("No tasks available.");

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine("----------------------------------");

                Console.WriteLine("Task ID: " + task.Id);
                Console.WriteLine("Title: " + task.Title);
                Console.WriteLine("Subject: " + task.SubjectCode);

                Console.WriteLine("Deadline: " +
                    task.Deadline.ToString("MMM dd, yyyy"));

                Console.WriteLine("Points: " + task.Points);

                Console.WriteLine("Status: " +
                    (task.IsCompleted ? "Completed" : "Pending"));

                if (task.IsOverdue())
                    Console.WriteLine("WARNING: OVERDUE");
            }

            Pause();
        }
        static void AddTask()
        {
            Console.Clear();

            Console.WriteLine("========== ADD NEW TASK ==========");

            if (tracker.GetSubjects().Count == 0)
            {
                Console.WriteLine("Please add a subject first.");
                Pause();
                return;
            }

            foreach (Subject s in tracker.GetSubjects())
            {
                Console.WriteLine(s.CourseCode + " - " + s.Name);
            }

            Console.Write("\nTask Title: ");
            string title = GetValidInput(Console.ReadLine());

            Console.Write("Subject Code: ");
            string subjectCode = GetValidInput(Console.ReadLine());

            if (tracker.FindSubject(subjectCode) == null)
            {
                Console.WriteLine("Subject not found!");
                Pause();
                return;
            }

            Console.Write("Deadline (yyyy-MM-dd): ");

            if (!DateTime.TryParse(Console.ReadLine(), out DateTime deadline))
            {
                Console.WriteLine("Invalid date!");
                Pause();
                return;
            }

            //Console.Write("Task Points: ");

            //if (!int.TryParse(Console.ReadLine(), out int points) ||
            //    points < 0)
            //{
            //    Console.WriteLine("Invalid points!");
            //    Pause();
            //    return;
            //}

            int points = 0;

            points++;

            tracker.AddTask(title, deadline, subjectCode, points);

            Console.WriteLine("Task added successfully!");

            Pause();
        }
        static void CompleteTask(Student user)
        {
            Console.Clear();

            Console.WriteLine("========== COMPLETE TASK ==========");

            List<TaskItem> pending = tracker.GetDueTasks();

            if (pending.Count == 0)
            {
                Console.WriteLine("No pending tasks!");
                Pause();
                return;
            }

            foreach (TaskItem task in pending)
            {
                Console.WriteLine(
                    "ID: " + task.Id +
                    " | " + task.Title +
                    " | Points: " + task.Points);
            }

            Console.Write("\nEnter Task ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid task ID!");
                Pause();
                return;
            }

            TaskItem selected = tracker.FindTask(id);

            if (selected == null || selected.IsCompleted)
            {
                Console.WriteLine("Task not found or already completed!");
                Pause();
                return;
            }

            tracker.CompleteTask(id);

            SyncPoints(user);

            Console.WriteLine("\nTask completed successfully!");
            Console.WriteLine("Updated points: " + user.Points);

            Pause();
        }
        //===============[Calendar Menus]============================
        static void ViewCalendar(Student user)
        {
            DateTime selectedDate = DateTime.Today;

            while (true)
            {
                Console.Clear();

                DisplayStudentCalendar(selectedDate);

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.LeftArrow:
                        selectedDate = selectedDate.AddDays(-1);
                        break;

                    case ConsoleKey.RightArrow:
                        selectedDate = selectedDate.AddDays(1);
                        break;

                    case ConsoleKey.UpArrow:
                        selectedDate = selectedDate.AddDays(-7);
                        break;

                    case ConsoleKey.DownArrow:
                        selectedDate = selectedDate.AddDays(7);
                        break;

                    case ConsoleKey.Enter:
                        ViewCalendarDay(selectedDate);
                        break;

                    case ConsoleKey.A:
                        AddCalendarEvent(user, selectedDate);
                        break;

                    case ConsoleKey.E:
                        EditCalendarEvent(user, selectedDate);
                        break;

                    case ConsoleKey.D:
                        DeleteCalendarEvent(user, selectedDate);
                        break;

                    case ConsoleKey.T:
                        selectedDate = DateTime.Today;
                        break;

                    case ConsoleKey.Escape:
                        SaveCalendarEvents(user);
                        return;
                }
            }
        }
        static void DisplayStudentCalendar(DateTime selectedDate)
        {
            DateTime firstDay = new DateTime(
                selectedDate.Year, selectedDate.Month, 1);

            int startDay = (int)firstDay.DayOfWeek;

            int daysInMonth = DateTime.DaysInMonth(
                selectedDate.Year, selectedDate.Month);

            Console.WriteLine("======================================================");
            Console.WriteLine("                    MY CALENDAR");
            Console.WriteLine("======================================================");

            Console.WriteLine("Today: " +
                DateTime.Today.ToString("MMMM dd, yyyy"));

            Console.WriteLine("Events: " + calendarManager.TotalEvents);

            Console.WriteLine();
            Console.WriteLine("                    " +
                selectedDate.ToString("MMMM yyyy"));

            Console.WriteLine(
                "   SUN       MON       TUE       WED       THU       FRI       SAT");

            for (int i = 0; i < startDay; i++)
                Console.Write("              ");

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = new DateTime(
                    selectedDate.Year, selectedDate.Month, day);

                bool hasEvent = calendarManager.HasEvents(date);

                bool hasTask = tracker.GetTasksOn(date).Count > 0;

                string marker = hasEvent && hasTask ? "*" :
                    hasEvent ? "E" :
                    hasTask ? "T" : " ";

                if (date.Date == selectedDate.Date)
                {
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (date.Date == DateTime.Today)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (hasEvent || hasTask)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }

                Console.Write(" {0,2}{1}       ", day, marker);

                Console.ResetColor();

                if ((day + startDay) % 7 == 0)
                    Console.WriteLine();
            }

            Console.WriteLine();

            Console.WriteLine("\nSelected: " +
                selectedDate.ToString("dddd, MMMM dd, yyyy"));

            Console.WriteLine(
                "Legend: E = Event | T = Task | * = Both");

            Console.WriteLine("\n--- SELECTED DAY PREVIEW ---");

            List<CalendarEvent> events =
                calendarManager.GetEventsOn(selectedDate);

            List<TaskItem> tasks =
                tracker.GetTasksOn(selectedDate);

            if (events.Count == 0 && tasks.Count == 0)
            {
                Console.WriteLine("Nothing scheduled for this day.");
            }

            foreach (CalendarEvent e in events)
            {
                Console.WriteLine(
                    "[EVENT] " + e.Time + " | " + e.Title +
                    " | " + e.SubjectCode);
            }

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine(
                    "[TASK] " + task.Title + " | " +
                    task.SubjectCode);
            }

            Console.WriteLine("----------------------------------");

            Console.WriteLine("[A] Add Event");
            Console.WriteLine("[E] Edit Event");
            Console.WriteLine("[D] Delete Event");
            Console.WriteLine("[ENTER] View Day");
            Console.WriteLine("[T] Today");
            Console.WriteLine("[ESC] Back");
        }
        static void ViewCalendarDay(DateTime date)
        {
            Console.Clear();

            Console.WriteLine("========== DAILY SCHEDULE ==========");

            Console.WriteLine(
                date.ToString("dddd, MMMM dd, yyyy"));

            List<CalendarEvent> events =
                calendarManager.GetEventsOn(date);

            List<TaskItem> tasks =
                tracker.GetTasksOn(date);

            Console.WriteLine("\n--- EVENTS ---");

            if (events.Count == 0)
                Console.WriteLine("No events scheduled.");

            foreach (CalendarEvent e in events)
            {
                Console.WriteLine("----------------------------------");

                Console.WriteLine("Event ID: " + e.Id);
                Console.WriteLine("Title: " + e.Title);
                Console.WriteLine("Time: " + e.Time);
                Console.WriteLine("Subject: " + e.SubjectCode);
                Console.WriteLine("Repeats: " + e.Recurrence);
            }

            Console.WriteLine("\n--- TASK DEADLINES ---");

            if (tasks.Count == 0)
                Console.WriteLine("No tasks due.");

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine("----------------------------------");

                Console.WriteLine("Task ID: " + task.Id);
                Console.WriteLine("Title: " + task.Title);
                Console.WriteLine("Subject: " + task.SubjectCode);
                Console.WriteLine("Points: " + task.Points);

                Console.WriteLine("Status: " +
                    (task.IsCompleted ? "Completed" : "Pending"));
            }

            Pause();
        }
        static void AddCalendarEvent(Student user, DateTime selectedDate)
        {
            Console.Clear();

            Console.WriteLine("========== ADD CALENDAR EVENT ==========");

            Console.Write("Event title: ");
            string title = GetValidInput(Console.ReadLine());

            Console.Write("Event time (e.g. 09:30 AM): ");

            if (!DateTime.TryParse(Console.ReadLine(), out DateTime parsedTime))
            {
                Console.WriteLine("Invalid time.");
                Pause();
                return;
            }

            string subjectCode = "None";

            Console.Write("Assign to a subject? (Y/N): ");

            string answer = (Console.ReadLine() ?? "").Trim();

            if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                foreach (Subject s in tracker.GetSubjects())
                {
                    Console.WriteLine(
                        s.CourseCode + " - " + s.Name);
                }

                Console.Write("Subject code: ");

                string inputCode = (Console.ReadLine() ?? "").Trim();

                if (tracker.FindSubject(inputCode) == null)
                {
                    Console.WriteLine("Subject not found.");
                    Pause();
                    return;
                }

                subjectCode = inputCode;
            }

            string recurrence = "None";

            DateTime endDate = selectedDate.Date;

            Console.Write("Recurring event? (Y/N): ");

            string recurringAnswer =
                (Console.ReadLine() ?? "").Trim();

            if (recurringAnswer.Equals("Y",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("[1] Daily");
                Console.WriteLine("[2] Weekly");
                Console.WriteLine("[3] Monthly");
                Console.WriteLine("[4] Yearly");

                Console.Write("Frequency: ");

                string frequency = Console.ReadLine();

                switch (frequency)
                {
                    case "1":
                        recurrence = "Daily";
                        break;

                    case "2":
                        recurrence = "Weekly";
                        break;

                    case "3":
                        recurrence = "Monthly";
                        break;

                    case "4":
                        recurrence = "Yearly";
                        break;

                    default:
                        Console.WriteLine("Invalid recurrence.");
                        Pause();
                        return;
                }

                Console.Write("Repeat until (yyyy-MM-dd): ");

                if (!DateTime.TryParse(Console.ReadLine(), out endDate))
                {
                    Console.WriteLine("Invalid end date.");
                    Pause();
                    return;
                }

                endDate = endDate.Date;

                if (endDate < selectedDate.Date ||
                    endDate > selectedDate.Date.AddYears(10))
                {
                    Console.WriteLine("Invalid recurrence end date.");
                    Pause();
                    return;
                }
            }
            else if (!recurringAnswer.Equals("N",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Please enter Y or N.");
                Pause();
                return;
            }

            CalendarEvent newEvent = new CalendarEvent(
                calendarManager.GetNextEventId(),
                title,
                selectedDate.Date,
                parsedTime.ToString("hh:mm tt"),
                subjectCode,
                recurrence,
                endDate
            );

            calendarManager.AddEvent(newEvent);

            SaveCalendarEvents(user);

            Console.WriteLine("\nEvent added successfully!");

            Pause();
        }
        static void EditCalendarEvent(Student user, DateTime selectedDate)
        {
            Console.Clear();

            Console.WriteLine("========== EDIT CALENDAR EVENT ==========");

            List<CalendarEvent> events =
                calendarManager.GetEventsOn(selectedDate);

            if (events.Count == 0)
            {
                Console.WriteLine("No events available to edit.");
                Pause();
                return;
            }

            for (int i = 0; i < events.Count; i++)
            {
                CalendarEvent e = events[i];

                Console.WriteLine(
                    "[" + (i + 1) + "] " + e.Title +
                    " | " + e.Time +
                    " | ID: " + e.Id);
            }

            Console.Write("\nSelect event: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > events.Count)
            {
                Console.WriteLine("Invalid selection.");
                Pause();
                return;
            }

            CalendarEvent selected = events[choice - 1];

            Console.WriteLine("\nLeave blank to keep existing value.");

            Console.Write("New title (" + selected.Title + "): ");

            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
                title = selected.Title;
            else
                title = title.Trim();

            Console.Write("New date (" +
                selected.StartDate.ToString("yyyy-MM-dd") + "): ");

            string dateInput = Console.ReadLine();

            DateTime newDate = selected.StartDate;

            if (!string.IsNullOrWhiteSpace(dateInput) &&
                !DateTime.TryParse(dateInput, out newDate))
            {
                Console.WriteLine("Invalid date.");
                Pause();
                return;
            }

            Console.Write("New time (" + selected.Time + "): ");

            string timeInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(timeInput))
            {
                if (!DateTime.TryParse(timeInput, out DateTime parsedTime))
                {
                    Console.WriteLine("Invalid time.");
                    Pause();
                    return;
                }

                timeInput = parsedTime.ToString("hh:mm tt");
            }
            else
            {
                timeInput = selected.Time;
            }

            Console.Write("New end date (" +
                selected.EndDate.ToString("yyyy-MM-dd") + "): ");

            string endInput = Console.ReadLine();

            DateTime newEndDate = selected.EndDate;

            if (!string.IsNullOrWhiteSpace(endInput) &&
                !DateTime.TryParse(endInput, out newEndDate))
            {
                Console.WriteLine("Invalid end date.");
                Pause();
                return;
            }

            newEndDate = newEndDate.Date;

            if (newEndDate < newDate.Date)
            {
                Console.WriteLine("End date cannot be before start date.");
                Pause();
                return;
            }

            if (selected.Recurrence == "None")
                newEndDate = newDate.Date;

            bool updated = calendarManager.UpdateEvent(
                selected.Id,
                title,
                newDate,
                timeInput,
                selected.SubjectCode,
                selected.Recurrence,
                newEndDate
            );

            if (updated)
            {
                SaveCalendarEvents(user);

                Console.WriteLine("\nEvent updated successfully!");
            }
            else
            {
                Console.WriteLine("Unable to update event.");
            }

            Pause();
        }
        static void DeleteCalendarEvent(Student user, DateTime selectedDate)
        {
            Console.Clear();

            Console.WriteLine("========== DELETE CALENDAR EVENT ==========");

            List<CalendarEvent> events =
                calendarManager.GetEventsOn(selectedDate);

            if (events.Count == 0)
            {
                Console.WriteLine("No events available.");
                Pause();
                return;
            }

            for (int i = 0; i < events.Count; i++)
            {
                CalendarEvent e = events[i];

                Console.WriteLine(
                    "[" + (i + 1) + "] " + e.Title +
                    " | " + e.Time);
            }

            Console.Write("\nSelect event to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > events.Count)
            {
                Console.WriteLine("Invalid selection.");
                Pause();
                return;
            }

            CalendarEvent selected = events[choice - 1];

            Console.Write("Are you sure? (Y/N): ");

            string confirmation = Console.ReadLine();

            if (confirmation.Equals("Y",
                StringComparison.OrdinalIgnoreCase))
            {
                calendarManager.DeleteEvent(selected.Id);

                SaveCalendarEvents(user);

                Console.WriteLine("Event deleted successfully!");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }

            Pause();
        }
        //===============[Grade Calculator Menus]============================
        static void GradeCalculatorMenu(Student user)
        {
            gradeCalculator.Clear();

            bool back = false;

            while (!back)
            {
                Console.Clear();

                List<GradeComponent> components =
                    gradeCalculator.GetComponents();

                Console.WriteLine("========================================");
                Console.WriteLine("             GRADE CALCULATOR");
                Console.WriteLine("========================================");

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("{0,-15}{1,-12}{2,-10}",
                    "Component", "Grade", "Weight");
                Console.WriteLine("----------------------------------------");

                foreach (GradeComponent component in components)
                {
                    Console.WriteLine("{0,-15}{1,-12}{2,-10}",
                        component.ComponentName,
                        component.Grade.ToString("0.00"),
                        component.Weight.ToString("0.00") + "%");
                }

                double totalWeight = components.Sum(c => c.Weight);

                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Total Weight: " +
                    totalWeight.ToString("0.00") + "%");

                if (components.Count > 0)
                {
                    double totalGrade =
                        components.Sum(c => c.Grade * c.Weight) /
                        totalWeight;

                    Console.WriteLine("\n========================================");
                    Console.WriteLine("          YOUR CURRENT GRADE");
                    Console.WriteLine("========================================");

                    Console.WriteLine("             " +
                        totalGrade.ToString("0.00"));

                    if (Math.Abs(totalWeight - 100) < 0.000001)
                        Console.WriteLine("       Complete Weight");
                    else
                        Console.WriteLine("       Incomplete Weight");
                }
                else
                {
                    Console.WriteLine("\nEnter your grades to get started!");
                }

                Console.WriteLine("\n========================================");
                Console.WriteLine("[1] Add Grade");
                Console.WriteLine("[2] Edit Grade or Weight");
                Console.WriteLine("[3] Remove Grade");
                Console.WriteLine("[4] Back");
                Console.WriteLine("========================================");

                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddGradeComponent();
                        break;

                    case "2":
                        EditGradeComponent();
                        break;

                    case "3":
                        DeleteGradeComponent();
                        break;

                    case "4":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }
        static void AddGradeComponent()
        {
            Console.Clear();

            Console.WriteLine("========== ADD GRADE ==========");

            Console.Write("Component Name: ");
            string name = GetValidInput(Console.ReadLine());

            if (gradeCalculator.GetComponents().Any(c =>
                c.ComponentName.Equals(name,
                    StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Component already exists!");
                Pause();
                return;
            }

            Console.Write("Enter Grade (0-100): ");

            if (!double.TryParse(Console.ReadLine(), out double grade) ||
                grade < 0 || grade > 100)
            {
                Console.WriteLine("Invalid grade!");
                Pause();
                return;
            }

            Console.Write("Enter Weight (1-100%): ");

            if (!double.TryParse(Console.ReadLine(), out double weight) ||
                weight <= 0 || weight > 100)
            {
                Console.WriteLine("Invalid weight!");
                Pause();
                return;
            }

            double currentWeight =
                gradeCalculator.GetComponents().Sum(c => c.Weight);

            if (currentWeight + weight > 100)
            {
                Console.WriteLine("Total weight cannot exceed 100%.");
                Pause();
                return;
            }

            gradeCalculator.AddComponent(
                new GradeComponent("General", name, grade, weight));

            Console.WriteLine("\nGrade added successfully!");

            Pause();
        }
        static void EditGradeComponent()
        {
            Console.Clear();

            Console.WriteLine("========== EDIT GRADE ==========");

            List<GradeComponent> components =
                gradeCalculator.GetComponents();

            if (components.Count == 0)
            {
                Console.WriteLine("No grades available to edit.");
                Pause();
                return;
            }

            for (int i = 0; i < components.Count; i++)
            {
                Console.WriteLine("[" + (i + 1) + "] " +
                    components[i].ComponentName +
                    " | Grade: " + components[i].Grade +
                    " | Weight: " + components[i].Weight + "%");
            }

            Console.Write("\nSelect grade to edit: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > components.Count)
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            GradeComponent selected = components[choice - 1];

            Console.WriteLine("\nEditing: " + selected.ComponentName);

            Console.Write("Enter new grade (0-100): ");

            if (!double.TryParse(Console.ReadLine(), out double grade) ||
                grade < 0 || grade > 100)
            {
                Console.WriteLine("Invalid grade!");
                Pause();
                return;
            }

            Console.Write("Enter new weight (1-100%): ");

            if (!double.TryParse(Console.ReadLine(), out double weight) ||
                weight <= 0 || weight > 100)
            {
                Console.WriteLine("Invalid weight!");
                Pause();
                return;
            }

            double otherWeights = components
                .Where(c => c != selected)
                .Sum(c => c.Weight);

            if (otherWeights + weight > 100)
            {
                Console.WriteLine("Total weight cannot exceed 100%.");
                Pause();
                return;
            }

            selected.UpdateGrade(grade);
            selected.UpdateWeight(weight);

            Console.WriteLine("\nGrade updated successfully!");

            Pause();
        }
        static void DeleteGradeComponent()
        {
            Console.Clear();

            Console.WriteLine("========== DELETE GRADE COMPONENT ==========");

            List<GradeComponent> components =
                gradeCalculator.GetComponents();

            if (components.Count == 0)
            {
                Console.WriteLine("No grade components available to delete.");
                Pause();
                return;
            }

            // Display all grade components
            for (int i = 0; i < components.Count; i++)
            {
                Console.WriteLine("[" + (i + 1) + "] " +
                    components[i].ComponentName +
                    " | Grade: " + components[i].Grade +
                    " | Weight: " + components[i].Weight + "%");
            }

            Console.Write("\nSelect component to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > components.Count)
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            GradeComponent selected = components[choice - 1];

            Console.Write("\nAre you sure you want to delete " +
                selected.ComponentName + "? (Y/N): ");

            string confirmation = Console.ReadLine();

            if (confirmation.Equals("Y",
                StringComparison.OrdinalIgnoreCase))
            {
                gradeCalculator.RemoveComponent(selected);

                Console.WriteLine("\nGrade component deleted successfully!");
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
            }

            Pause();
        }
        //===============[Acheivement + Attendance Menus]============================
        static void ViewAchievements(Student user)
        {
            Console.Clear();

            int points = user.Points;

            List<Achievement> unlocked =
                achievementManager.GetUnlockedAchievements(points);

            List<Achievement> locked =
                achievementManager.GetLockedAchievements(points);

            Console.WriteLine("========================================");
            Console.WriteLine("           MY ACHIEVEMENTS");
            Console.WriteLine("========================================");

            Console.WriteLine("Student: " + user.Name);
            Console.WriteLine("Total Points: " + points + " XP");

            Console.WriteLine("----------------------------------------");

            Console.WriteLine("Unlocked Achievements: " +
                unlocked.Count + "/" +
                achievementManager.GetAllAchievements().Count);

            Console.WriteLine("\n========== UNLOCKED ==========");

            if (unlocked.Count == 0)
            {
                Console.WriteLine("No achievements unlocked yet.");
                Console.WriteLine("Complete tasks to earn points!");
            }

            foreach (Achievement a in unlocked)
            {
                Console.WriteLine("\n[UNLOCKED] " + a.Name);
                Console.WriteLine(a.Description);
                Console.WriteLine("Required Points: " +
                    a.RequiredPoints + " XP");
            }

            Console.WriteLine("\n========== LOCKED ==========");

            foreach (Achievement a in locked)
            {
                Console.WriteLine("\n[LOCKED] " + a.Name);
                Console.WriteLine(a.Description);
                Console.WriteLine("Required Points: " +
                    a.RequiredPoints + " XP");

                Console.WriteLine("Points Needed: " +
                    (a.RequiredPoints - points));
            }

            Console.WriteLine("\n========================================");

            int nextMilestone =
                achievementManager.GetNextMilestone(points);

            if (nextMilestone > 0)
            {
                double progress =
                    achievementManager.GetProgressToNextAchievement(points);

                int remaining = nextMilestone - points;

                Console.WriteLine("NEXT ACHIEVEMENT");
                Console.WriteLine("Next Milestone: " +
                    nextMilestone + " XP");

                Console.WriteLine("Points Remaining: " +
                    remaining + " XP");

                int width = 20;
                int filled = (int)(progress / 100 * width);

                string bar =
                    new string('#', filled) +
                    new string('-', width - filled);

                Console.WriteLine("\nProgress:");
                Console.WriteLine("[" + bar + "] " +
                    progress.ToString("0.00") + "%");
            }
            else
            {
                Console.WriteLine("Congratulations!");
                Console.WriteLine("You unlocked every achievement!");
            }

            Console.WriteLine("========================================");

            Pause();
        }
        static void SubmitAttendance(Student user)
        {
            Console.Clear();

            Console.WriteLine("========== SUBMIT ATTENDANCE ==========");

            List<AttendanceRecord> records = ReadAllAttendance();

            List<KeyValuePair<CalendarEvent, DateTime>> available =
                new List<KeyValuePair<CalendarEvent, DateTime>>();

            foreach (CalendarEvent e in calendarManager.GetAllEvents())
            {
                DateTime lastDate = e.EndDate.Date;

                if (lastDate > DateTime.Today)
                    lastDate = DateTime.Today;

                for (DateTime date = e.StartDate.Date;
                    date <= lastDate;
                    date = date.AddDays(1))
                {
                    if (!e.OccursOn(date))
                        continue;

                    bool alreadySubmitted = records.Any(a =>
                        a.StudentEmail.Equals(user.Email,
                            StringComparison.OrdinalIgnoreCase) &&
                        a.EventId == e.Id &&
                        a.SubjectCode.Equals(e.SubjectCode,
                            StringComparison.OrdinalIgnoreCase) &&
                        a.OccurrenceDate == date);

                    if (!alreadySubmitted)
                    {
                        available.Add(
                            new KeyValuePair<CalendarEvent, DateTime>(
                                e, date));
                    }
                }
            }

            if (available.Count == 0)
            {
                Console.WriteLine(
                    "No available attendance submissions.");

                Pause();
                return;
            }

            Console.WriteLine("\n--- AVAILABLE CLASSES ---");

            for (int i = 0; i < available.Count; i++)
            {
                CalendarEvent e = available[i].Key;
                DateTime date = available[i].Value;

                Console.WriteLine("----------------------------------");

                Console.WriteLine("[" + (i + 1) + "] " + e.Title);
                Console.WriteLine("Subject: " + e.SubjectCode);
                Console.WriteLine("Date: " + date.ToString("MMM dd, yyyy"));
                Console.WriteLine("Time: " + e.Time);
            }

            Console.Write("\nSelect class: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > available.Count)
            {
                Console.WriteLine("Invalid selection.");
                Pause();
                return;
            }

            CalendarEvent selectedEvent = available[choice - 1].Key;

            DateTime occurrenceDate = available[choice - 1].Value;

            AttendanceRecord newRecord = new AttendanceRecord(
                user.Email,
                selectedEvent.Id,
                selectedEvent.SubjectCode,
                occurrenceDate,
                "Pending",
                "Pending"
            );

            records.Add(newRecord);

            SaveAllAttendance(records);

            Console.WriteLine("\nAttendance submitted successfully!");

            Console.WriteLine("Class: " + selectedEvent.Title);

            Console.WriteLine("Date: " +
                occurrenceDate.ToString("MMM dd, yyyy"));

            Console.WriteLine("Verification: Pending");

            Console.WriteLine(
                "\nPlease wait for your teacher to verify your attendance.");

            Pause();
        }

        //===============[Teacher Menus]============================
        static void TeacherMenu(Teacher user)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("           TEACHER MENU");
                Console.WriteLine("==================================");

                Console.WriteLine("Welcome, " + user.Name);

                Console.WriteLine("Assigned Subjects: " +
                    user.AssignedSubjects.Count);

                Console.WriteLine("----------------------------------");

                Console.WriteLine("[1] View Dashboard");
                Console.WriteLine("[2] View Assigned Subjects");
                Console.WriteLine("[3] Manage Attendance");
                Console.WriteLine("[4] Contact Support");
                Console.WriteLine("[5] Log Out");

                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TeacherDashboard(user);
                        break;

                    case "2":
                        ViewAssignedSubjects(user);
                        break;

                    case "3":
                        TeacherAttendance(user);
                        break;

                    case "4":
                        user.contactSupport();
                        Pause();
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }
        static void TeacherAttendance(Teacher user)
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== TEACHER ATTENDANCE ==========");

                Console.WriteLine("[1] Verify Student Attendance");
                Console.WriteLine("[2] View Verified Attendance");
                Console.WriteLine("[3] View Attendance Summary");
                Console.WriteLine("[4] Back");

                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        VerifyStudentAttendance(user);
                        break;

                    case "2":
                        ViewVerifiedAttendance(user);
                        break;

                    case "3":
                        TeacherAttendanceSummary(user);
                        break;

                    case "4":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }
        static void TeacherDashboard(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== TEACHER DASHBOARD ==========");

            Console.WriteLine("Name: " + user.Name);
            Console.WriteLine("Email: " + user.Email);

            Console.WriteLine("\n--- ASSIGNED SUBJECTS ---");

            foreach (string code in user.AssignedSubjects)
            {
                Console.WriteLine(code);
            }

            Console.WriteLine("\nTotal Assigned Subjects: " +
                user.AssignedSubjects.Count);

            Pause();
        }
        static void ViewAssignedSubjects(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== ASSIGNED SUBJECTS ==========");

            if (user.AssignedSubjects.Count == 0)
                Console.WriteLine("No assigned subjects.");

            foreach (string code in user.AssignedSubjects)
            {
                Console.WriteLine("----------------------------------");

                Console.WriteLine("Course Code: " + code);
            }

            Pause();
        }
        //===============[Attendance Menus]============================
        static void VerifyStudentAttendance(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== VERIFY ATTENDANCE ==========");

            List<AttendanceRecord> records = ReadAllAttendance();

            List<AttendanceRecord> pending = records
                .Where(a =>
                    user.TeachesSubject(a.SubjectCode) &&
                    a.VerificationStatus == "Pending")
                .OrderBy(a => a.OccurrenceDate)
                .ToList();

            if (pending.Count == 0)
            {
                Console.WriteLine("No pending submissions.");
                Pause();
                return;
            }

            for (int i = 0; i < pending.Count; i++)
            {
                AttendanceRecord record = pending[i];

                Student s = student.OfType<Student>()
                    .FirstOrDefault(x =>
                        x.Email.Equals(record.StudentEmail,
                            StringComparison.OrdinalIgnoreCase));

                string studentName = s != null
                    ? s.Name : record.StudentEmail;

                Console.WriteLine("----------------------------------");

                Console.WriteLine("[" + (i + 1) + "] " + studentName);

                Console.WriteLine("Subject: " + record.SubjectCode);
                Console.WriteLine("Event ID: " + record.EventId);

                Console.WriteLine("Date: " +
                    record.OccurrenceDate.ToString("MMM dd, yyyy"));

                Console.WriteLine("Status: Pending");
            }

            Console.Write("\nSelect submission to verify: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > pending.Count)
            {
                Console.WriteLine("Invalid selection.");
                Pause();
                return;
            }

            AttendanceRecord selected = pending[choice - 1];

            Console.WriteLine("\n========== VERIFICATION ==========");

            Console.WriteLine("[1] Approve as Present");
            Console.WriteLine("[2] Approve as Late");
            Console.WriteLine("[3] Approve as Absent");
            Console.WriteLine("[4] Reject Submission");
            Console.WriteLine("[5] Cancel");

            Console.Write("\nChoose action: ");

            string action = Console.ReadLine();

            switch (action)
            {
                case "1":
                    selected.Verify("Present");
                    break;

                case "2":
                    selected.Verify("Late");
                    break;

                case "3":
                    selected.Verify("Absent");
                    break;

                case "4":
                    selected.Reject();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    Pause();
                    return;
            }

            SaveAllAttendance(records);

            Console.WriteLine("\nVerification completed!");

            Console.WriteLine("Student: " + selected.StudentEmail);
            Console.WriteLine("Final Status: " + selected.Status);
            Console.WriteLine("Verification: " +
                selected.VerificationStatus);

            Pause();
        }
        static void ViewVerifiedAttendance(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== VERIFIED ATTENDANCE ==========");

            List<AttendanceRecord> verified = ReadAllAttendance()
                .Where(a =>
                    user.TeachesSubject(a.SubjectCode) &&
                    a.VerificationStatus == "Verified")
                .OrderByDescending(a => a.OccurrenceDate)
                .ToList();

            if (verified.Count == 0)
            {
                Console.WriteLine("No verified records found.");
                Pause();
                return;
            }

            foreach (AttendanceRecord record in verified)
            {
                Student s = student.OfType<Student>()
                    .FirstOrDefault(x =>
                        x.Email.Equals(record.StudentEmail,
                            StringComparison.OrdinalIgnoreCase));

                string studentName = s != null
                    ? s.Name : record.StudentEmail;

                Console.WriteLine("----------------------------------");

                Console.WriteLine("Student: " + studentName);
                Console.WriteLine("Subject: " + record.SubjectCode);
                Console.WriteLine("Event ID: " + record.EventId);

                Console.WriteLine("Date: " +
                    record.OccurrenceDate.ToString("MMM dd, yyyy"));

                Console.WriteLine("Attendance: " + record.Status);
                Console.WriteLine("Verification: Verified");
            }

            Console.WriteLine("\nTotal Verified: " + verified.Count);

            Pause();
        }
        static void TeacherAttendanceSummary(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== ATTENDANCE SUMMARY ==========");

            List<AttendanceRecord> records = ReadAllAttendance()
                .Where(a => user.TeachesSubject(a.SubjectCode))
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("No attendance records available.");
                Pause();
                return;
            }

            foreach (string subject in user.AssignedSubjects)
            {
                List<AttendanceRecord> subjectRecords = records
                    .Where(a => a.SubjectCode.Equals(subject,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                int present = subjectRecords.Count(a =>
                    a.VerificationStatus == "Verified" &&
                    a.Status == "Present");

                int late = subjectRecords.Count(a =>
                    a.VerificationStatus == "Verified" &&
                    a.Status == "Late");

                int absent = subjectRecords.Count(a =>
                    a.VerificationStatus == "Verified" &&
                    a.Status == "Absent");

                int pending = subjectRecords.Count(a =>
                    a.VerificationStatus == "Pending");

                int rejected = subjectRecords.Count(a =>
                    a.VerificationStatus == "Rejected");

                int verified = present + late + absent;

                double attendanceRate = verified > 0
                    ? (double)(present + late) / verified * 100
                    : 0;

                Console.WriteLine("\n==================================");
                Console.WriteLine("SUBJECT: " + subject);
                Console.WriteLine("==================================");

                Console.WriteLine("Present: " + present);
                Console.WriteLine("Late: " + late);
                Console.WriteLine("Absent: " + absent);

                Console.WriteLine("----------------------------------");

                Console.WriteLine("Total Verified: " + verified);
                Console.WriteLine("Pending: " + pending);
                Console.WriteLine("Rejected: " + rejected);

                Console.WriteLine("----------------------------------");

                Console.WriteLine("Attendance Rate: " +
                    attendanceRate.ToString("0.00") + "%");
            }

            Pause();
        }

        //===============[TextFile Menus]============================
        static void LoadStudents(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            list.Clear();

            foreach (string line in file.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length == 4 &&
                    int.TryParse(parts[3], out int points))
                {
                    list.Add(new Student(
                        parts[0].Trim(),
                        parts[1].Trim(),
                        parts[2].Trim(),
                        points));
                }
            }
        }
        static void LoadTeachers(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            list.Clear();

            foreach (string line in file.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length == 4)
                {
                    List<string> assignedSubjects = parts[3]
                        .Split(',')
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Select(s => s.Trim())
                        .ToList();

                    list.Add(new Teacher(
                        parts[0].Trim(),
                        parts[1].Trim(),
                        parts[2].Trim(),
                        assignedSubjects));
                }
            }
        }
        static void SyncPoints(Student user)
        {
            user.SyncPoints(tracker.CalculatePoints());

            studentFile.CreateIfMissing();

            List<string> updatedLines = new List<string>();

            foreach (string line in studentFile.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length == 4 &&
                    parts[0].Equals(user.Email,
                        StringComparison.OrdinalIgnoreCase))
                {
                    updatedLines.Add(user.ToFileLine());
                }
                else
                {
                    updatedLines.Add(line);
                }
            }

            studentFile.WriteLines(updatedLines.ToArray());
        }
        static void LoadTasks(Student user)
        {
            tasksFile.CreateIfMissing();

            foreach (string line in tasksFile.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] p = line.Split('|');

                if (p.Length < 2 ||
                    !p[1].Equals(user.Email,
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                if (p[0] == "SUBJECT" && p.Length == 5)
                {
                    tracker.LoadSubject(new Subject(
                        p[2], p[3], p[4]));
                }
                else if (p[0] == "TASK" && p.Length == 8)
                {
                    if (int.TryParse(p[2], out int id) &&
                        DateTime.TryParse(p[4], out DateTime deadline) &&
                        int.TryParse(p[6], out int points))
                    {
                        TaskItem task = new TaskItem(
                            id,
                            p[3],
                            deadline,
                            p[5],
                            points,
                            p[7] == "1"
                        );

                        tracker.LoadTask(task);
                    }
                }
            }
        }
        static void SaveTasks(Student user)
        {
            List<string> lines = new List<string>();

            foreach (string line in tasksFile.ReadLines())
            {
                string[] p = line.Split('|');

                if (p.Length > 1 &&
                    !p[1].Equals(user.Email,
                        StringComparison.OrdinalIgnoreCase))
                {
                    lines.Add(line);
                }
            }

            foreach (Subject s in tracker.GetSubjects())
            {
                lines.Add(
                    "SUBJECT|" + user.Email + "|" +
                    s.CourseCode + "|" +
                    s.Name + "|" +
                    s.TeacherName);
            }

            foreach (TaskItem t in tracker.GetTasks())
            {
                lines.Add(
                    "TASK|" + user.Email + "|" +
                    t.Id + "|" +
                    t.Title + "|" +
                    t.Deadline.ToString("yyyy-MM-dd") + "|" +
                    t.SubjectCode + "|" +
                    t.Points + "|" +
                    (t.IsCompleted ? "1" : "0"));
            }

            tasksFile.WriteLines(lines.ToArray());
        }
        static void LoadCalendarEvents(Student user)
        {
            calendarFile.CreateIfMissing();

            foreach (string line in calendarFile.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] p = line.Split('|');

                if (p.Length != 9 ||
                    p[0] != "EVENT" ||
                    !p[1].Equals(user.Email,
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!int.TryParse(p[2], out int id) ||
                    !DateTime.TryParse(p[4], out DateTime startDate) ||
                    !DateTime.TryParse(p[8], out DateTime endDate))
                    continue;

                CalendarEvent e = new CalendarEvent(
                    id,
                    p[3],
                    startDate,
                    p[5],
                    p[6],
                    p[7],
                    endDate
                );

                calendarManager.AddEvent(e);
            }
        }
        static void SaveCalendarEvents(Student user)
        {
            calendarFile.CreateIfMissing();

            List<string> lines = new List<string>();

            // Preserve other students' calendars.
            foreach (string line in calendarFile.ReadLines())
            {
                string[] p = line.Split('|');

                if (p.Length > 1 &&
                    (p[0] != "EVENT" ||
                     !p[1].Equals(user.Email,
                         StringComparison.OrdinalIgnoreCase)))
                {
                    lines.Add(line);
                }
            }

            // Save only the currently logged-in student's events.
            foreach (CalendarEvent e in calendarManager.GetAllEvents())
            {
                lines.Add(
                    "EVENT|" +
                    user.Email + "|" +
                    e.Id + "|" +
                    e.Title + "|" +
                    e.StartDate.ToString("yyyy-MM-dd") + "|" +
                    e.Time + "|" +
                    e.SubjectCode + "|" +
                    e.Recurrence + "|" +
                    e.EndDate.ToString("yyyy-MM-dd"));
            }

            calendarFile.WriteLines(lines.ToArray());
        }
        static List<AttendanceRecord> ReadAllAttendance()
        {
            List<AttendanceRecord> records =
                new List<AttendanceRecord>();

            attendanceFile.CreateIfMissing();

            foreach (string line in attendanceFile.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] p = line.Split('|');

                if ((p.Length != 5 && p.Length != 6) ||
                    !int.TryParse(p[0], out int eventId) ||
                    !DateTime.TryParse(p[3], out DateTime date))
                    continue;

                string status = p[4].Trim();

                string verificationStatus;

                if (p.Length == 6)
                {
                    verificationStatus = p[5].Trim();
                }
                else
                {
                    // Preserve compatibility with older records.
                    verificationStatus =
                        status.Equals("Pending",
                            StringComparison.OrdinalIgnoreCase)
                        ? "Pending"
                        : "Verified";
                }

                records.Add(new AttendanceRecord(
                    p[1].Trim(),
                    eventId,
                    p[2].Trim(),
                    date,
                    status,
                    verificationStatus
                ));
            }

            return records;
        }
        static void SaveAllAttendance(List<AttendanceRecord> records)
        {
            attendanceFile.CreateIfMissing();

            List<string> lines = new List<string>();

            foreach (AttendanceRecord record in records)
            {
                lines.Add(
                    record.EventId + "|" +
                    record.StudentEmail + "|" +
                    record.SubjectCode + "|" +
                    record.OccurrenceDate.ToString("yyyy-MM-dd") + "|" +
                    record.Status + "|" +
                    record.VerificationStatus);
            }

            attendanceFile.WriteLines(lines.ToArray());
        }

        //===============[UI Menus]============================
        static void ShowProgressBar()
        {
            int done = tracker.GetCompletedTasks().Count;
            int total = tracker.GetTasks().Count;

            int width = 20;
            int filled = 0;
            int percent = 0;

            if (total > 0)
            {
                filled = done * width / total;
                percent = done * 100 / total;
            }

            string bar =
                new string('#', filled) +
                new string('-', width - filled);

            Console.WriteLine(
                "Progress: [" + bar + "] " +
                percent + "% (" + done + "/" + total + " tasks)");
        }
        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        static string GetValidInput(string input)
        {
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input. Try again:");

                input = Console.ReadLine() ?? "";
            }

            return input.Trim();
        }
    }

}

