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
        public void SyncPoints(int points)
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
        public List<string> AssignedSubjects { get; private set; }

        public Teacher(string email, string pass, string name,
            List<string> assignedSubjects)
            : base(email, pass, name)
        {
            AssignedSubjects = assignedSubjects;
        }

        public bool TeachesSubject(string code)
        {
            return AssignedSubjects.Any(s =>
                s.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public string ToFileLine()
        {
            return Email + "|" + pass + "|" + Name + "|" +
                string.Join(",", AssignedSubjects);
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

    //===============[Classes for the functions of the program]============================
    internal class Subject
    {
        public string CourseCode { get; private set; }
        public string Name { get; private set; }
        public string TeacherName { get; private set; }

        public Subject(string courseCode, string name, string teacherName)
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

        public TaskItem(int id, string title, DateTime deadline,
            string subjectCode, int points, bool completed = false)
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
            return subjects.FirstOrDefault(
                s => s.CourseCode.Equals(code,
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
            return tasks
                .Where(t => t.SubjectCode.Equals(code,
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Deadline)
                .ToList();
        }

        public List<TaskItem> GetTasksOn(DateTime date)
        {
            return tasks
                .Where(t => t.Deadline.Date == date.Date)
                .OrderBy(t => t.Deadline)
                .ToList();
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
            return tasks
                .Where(t => t.IsCompleted)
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

        // GET NEXT EVENT ID
        public int GetNextEventId()
        {
            return nextEventId++;
        }

        // ADD EVENT
        public void AddEvent(CalendarEvent newEvent)
        {
            if (newEvent == null)
                return;

            events.Add(newEvent);

            // Update ID when loading saved events
            if (newEvent.Id >= nextEventId)
                nextEventId = newEvent.Id + 1;
        }

        // GET ALL EVENTS
        public List<CalendarEvent> GetAllEvents()
        {
            return events
                .OrderBy(e => e.StartDate)
                .ThenBy(e => e.Time)
                .ToList();
        }

        // GET EVENTS ON A SPECIFIC DATE
        // Includes recurring events
        public List<CalendarEvent> GetEventsOn(DateTime date)
        {
            return events
                .Where(e => e.OccursOn(date))
                .OrderBy(e => e.Time)
                .ToList();
        }

        // GET EVENTS WITHIN A DATE RANGE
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

        // CHECK IF A DATE HAS EVENTS
        public bool HasEvents(DateTime date)
        {
            return events.Any(e => e.OccursOn(date));
        }

        // FIND EVENT BY ID
        public CalendarEvent FindEvent(int id)
        {
            return events.FirstOrDefault(e => e.Id == id);
        }

        // DELETE EVENT
        public bool DeleteEvent(int id)
        {
            CalendarEvent selectedEvent = FindEvent(id);

            if (selectedEvent == null)
                return false;

            events.Remove(selectedEvent);

            return true;
        }

        // DELETE EVENT USING OBJECT
        public bool DeleteEvent(CalendarEvent selectedEvent)
        {
            if (selectedEvent == null)
                return false;

            return events.Remove(selectedEvent);
        }

        // GET TOTAL EVENTS
        public int TotalEvents
        {
            get { return events.Count; }
        }
    }


    //===============[Program]============================
    internal class Program
    {
        static List<User> teacher = new List<User>();
        static List<User> student = new List<User>();

        static TxtFileReader studentFile = new TxtFileReader("students.txt");
        static TxtFileReader teacherFile = new TxtFileReader("teachers.txt");
        static TxtFileReader tasksFile = new TxtFileReader("tasks.txt");
        static TxtFileReader calendarFile = new TxtFileReader("calendarEvents.txt");
        static TxtFileReader attendanceFile = new TxtFileReader("calendarAttendance.txt");

        static TaskTracker tracker = new TaskTracker();
        static CalendarManager calendarManager = new CalendarManager();

        static List<AttendanceRecord> attendanceRecords =
            new List<AttendanceRecord>();

        static int nextEventId = 1;
        static int nextTaskId = 1;

        //===============[Main]============================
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
                    continue;
                }
                else
                {
                    Console.WriteLine("\nLogin successful! Welcome, " + loggedIn.Name + ".");

                    // Short pause so the welcome message can be read, then the loading starts by itself
                    System.Threading.Thread.Sleep(1500);
                }

                ShowLoading();

                // The menu returned, so the user logged out: short pause, then back to the login
                System.Threading.Thread.Sleep(1000);

                if (role == "teacher")
                {
                    Teacher teacherUser = (Teacher)loggedIn;

                    // Load teacher's class-related attendance records here
                    // TeacherMenu(teacherUser);
                }
                else
                {
                    Student studentUser = (Student)loggedIn;

                    // Create a fresh tracker for this student
                    tracker = new TaskTracker();
                    calendarManager = new CalendarManager();
                    attendanceRecords = new List<AttendanceRecord>();
                    nextTaskId = 1;

                    // Load only this student's saved information
                    LoadTasks(studentUser);
                    LoadCalendarEvents(studentUser);

                    // Update points based on completed tasks
                    SyncPoints(studentUser);

                    // Open student menu
                    StudentMenu(studentUser);
                }

                // Save student information before returning to login
                if (role == "student")
                {
                    Student studentUser = (Student)loggedIn;

                    SaveTasks(studentUser);
                    SaveCalendarEvents(studentUser);
                }

            }
        }

        //===============[Methods for each Student Menu]============================
        static void StudentMenu(Student user)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("          STUDENT MENU");
                Console.WriteLine("==================================");
                Console.WriteLine("Welcome, " + user.Name + "!");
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
                Console.WriteLine("[8] View Attendance");
                Console.WriteLine("[9] Log Out");
                Console.WriteLine("==================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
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
                        ViewCalendar();
                        break;

                    case "7":
                        SubmitAttendance(user);
                        break;

                    case "8":
                        ViewAttendance(user);
                        break;

                    case "9":
                        running = false;
                        Console.WriteLine("Logging out...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }

        static void SubmitAttendance(Student user)
        {
            Console.Clear();

            Console.WriteLine("========== SUBMIT ATTENDANCE ==========");

            List<CalendarEvent> events =
                calendarManager.GetAllEvents()
                .Where(e => e.StartDate.Date <= DateTime.Today)
                .OrderByDescending(e => e.StartDate)
                .ToList();

            if (events.Count == 0)
            {
                Console.WriteLine("No available events to submit.");
                Pause();
                return;
            }

            List<AttendanceRecord> records =
                ReadAllAttendance();

            Console.WriteLine("\n--- Available Events ---");

            List<CalendarEvent> availableEvents =
                new List<CalendarEvent>();

            foreach (CalendarEvent e in events)
            {
                bool alreadySubmitted = records.Any(a =>
                    a.StudentEmail.Equals(user.Email,
                        StringComparison.OrdinalIgnoreCase) &&
                    a.EventId == e.Id &&
                    a.SubjectCode.Equals(e.SubjectCode,
                        StringComparison.OrdinalIgnoreCase) &&
                    a.OccurrenceDate == e.StartDate.Date);

                if (!alreadySubmitted)
                {
                    availableEvents.Add(e);
                }
            }

            if (availableEvents.Count == 0)
            {
                Console.WriteLine("You have already submitted attendance");
                Console.WriteLine("for all available events.");
                Pause();
                return;
            }

            for (int i = 0; i < availableEvents.Count; i++)
            {
                CalendarEvent e = availableEvents[i];

                Console.WriteLine("----------------------------------");
                Console.WriteLine("[" + (i + 1) + "] " + e.Title);
                Console.WriteLine("Subject: " + e.SubjectCode);
                Console.WriteLine("Date: " +
                    e.StartDate.ToString("MMM dd, yyyy"));
                Console.WriteLine("Time: " + e.Time);
            }

            Console.Write("\nSelect Event: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 ||
                choice > availableEvents.Count)
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            CalendarEvent selectedEvent =
                availableEvents[choice - 1];

            // Save the attendance request as Pending
            AttendanceRecord newRecord = new AttendanceRecord(
                user.Email,
                selectedEvent.Id,
                selectedEvent.SubjectCode,
                selectedEvent.StartDate,
                "Pending",
                "Pending"
            );

            records.Add(newRecord);

            // Save immediately so the submission is not lost
            SaveAllAttendance(records);

            Console.WriteLine("\nAttendance submitted successfully!");
            Console.WriteLine("Status: Pending Verification");
            Console.WriteLine("Please wait for your teacher to verify.");

            Pause();
        }


        static void ViewDashboard(Student user)
        {
            Console.Clear();
            Console.WriteLine("========== STUDENT DASHBOARD ==========");
            Console.WriteLine("Name: " + user.Name);
            Console.WriteLine("Email: " + user.Email);
            Console.WriteLine("Points: " + user.Points);
            Console.WriteLine("Total Tasks: " + tracker.GetTasks().Count);
            Console.WriteLine("Completed Tasks: " +
                tracker.GetCompletedTasks().Count);
            Console.WriteLine("Pending Tasks: " +
                tracker.GetDueTasks().Count);
            Console.WriteLine("Progress: " +
                tracker.CalculateProgress().ToString("0.00") + "%");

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
                        string teacherName = GetValidInput(Console.ReadLine());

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
            Console.WriteLine();

            List<TaskItem> tasks = tracker.GetTasks();

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
            }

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

            Console.WriteLine("\nAvailable Subjects:");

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

            Console.Write("Task Points: ");
            if (!int.TryParse(Console.ReadLine(), out int points) ||
                points < 0)
            {
                Console.WriteLine("Invalid points!");
                Pause();
                return;
            }

            tracker.AddTask(title, deadline, subjectCode, points);

            Console.WriteLine("\nTask added successfully!");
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

            Console.Write("\nEnter Task ID to complete: ");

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
            Console.WriteLine("Your updated points: " + user.Points);

            Pause();
        }

        static void ViewCalendar()
        {
            Console.Clear();
            Console.WriteLine("========== MY CALENDAR ==========");

            List<CalendarEvent> events = calendarManager.GetAllEvents();

            if (events.Count == 0)
            {
                Console.WriteLine("No calendar events available.");
            }

            foreach (CalendarEvent e in events)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine("Event ID: " + e.Id);
                Console.WriteLine("Title: " + e.Title);
                Console.WriteLine("Date: " +
                    e.StartDate.ToString("MMM dd, yyyy"));
                Console.WriteLine("Time: " + e.Time);
                Console.WriteLine("Subject: " + e.SubjectCode);
                Console.WriteLine("Recurrence: " + e.Recurrence);
                Console.WriteLine("Until: " +
                    e.EndDate.ToString("MMM dd, yyyy"));
            }

            Pause();
        }
        static void ViewAttendance(Student user)
        {
            Console.Clear();

            Console.WriteLine("========== MY ATTENDANCE ==========");

            List<AttendanceRecord> records =
                ReadAllAttendance()
                .Where(a => a.StudentEmail.Equals(
                    user.Email,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.OccurrenceDate)
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("\nNo attendance submissions found.");
                Pause();
                return;
            }

            foreach (AttendanceRecord record in records)
            {
                Console.WriteLine("----------------------------------");

                Console.WriteLine("Event ID: " + record.EventId);
                Console.WriteLine("Subject: " + record.SubjectCode);

                Console.WriteLine("Date: " +
                    record.OccurrenceDate.ToString("MMM dd, yyyy"));

                Console.WriteLine("Attendance: " + record.Status);

                Console.WriteLine("Verification: " +
                    record.VerificationStatus);
            }

            int pending = records.Count(a =>
                a.VerificationStatus == "Pending");

            int verified = records.Count(a =>
                a.VerificationStatus == "Verified");

            int rejected = records.Count(a =>
                a.VerificationStatus == "Rejected");

            Console.WriteLine("\n========== SUMMARY ==========");
            Console.WriteLine("Pending: " + pending);
            Console.WriteLine("Verified: " + verified);
            Console.WriteLine("Rejected: " + rejected);

            Pause();
        }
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

            string bar = new string('#', filled) +
                         new string('-', width - filled);

            Console.WriteLine(
                "Progress: [" + bar + "] " +
                percent + "% (" + done + "/" + total + " tasks)");
        }


        //===============[Methods for Teacher Menu]============================
        static void TeacherMenu(Teacher user)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("           TEACHER MENU");
                Console.WriteLine("==================================");
                Console.WriteLine("Welcome, " + user.Name + "!");
                Console.WriteLine("Assigned Subjects: " +
                    user.AssignedSubjects.Count);
                Console.WriteLine("----------------------------------");

                Console.WriteLine("[1] View Dashboard");
                Console.WriteLine("[2] View Assigned Subjects");
                Console.WriteLine("[3] Manage Attendance");
                Console.WriteLine("[4] Contact Support");
                Console.WriteLine("[X] Log Out");

                Console.WriteLine("==================================");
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

                    case "X":
                        running = false;
                        Console.WriteLine("Logging out...");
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

            Console.WriteLine("\n--- Assigned Subjects ---");

            foreach (string code in user.AssignedSubjects)
            {
                Subject subject = tracker.FindSubject(code);

                if (subject != null)
                {
                    Console.WriteLine(
                        code + " - " + subject.Name);
                }
                else
                {
                    Console.WriteLine(code);
                }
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
            {
                Console.WriteLine("No assigned subjects.");
            }

            foreach (string code in user.AssignedSubjects)
            {
                Subject subject = tracker.FindSubject(code);

                Console.WriteLine("----------------------------------");

                if (subject != null)
                {
                    Console.WriteLine("Course Code: " + subject.CourseCode);
                    Console.WriteLine("Subject Name: " + subject.Name);
                    Console.WriteLine("Teacher: " + subject.TeacherName);
                }
                else
                {
                    Console.WriteLine("Course Code: " + code);
                    Console.WriteLine("Subject information unavailable.");
                }
            }

            Pause();
        }

        static void TeacherAttendance(Teacher user)
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("       TEACHER ATTENDANCE");
                Console.WriteLine("==================================");

                Console.WriteLine("[1] View Pending Submissions");
                Console.WriteLine("[2] Verify Student Attendance");
                Console.WriteLine("[3] View Verified Attendance");
                Console.WriteLine("[4] View Attendance Summary");
                Console.WriteLine("[5] Back");

                Console.WriteLine("==================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewPendingAttendance(user);
                        break;

                    case "2":
                        VerifyStudentAttendance(user);
                        break;

                    case "3":
                        ViewVerifiedAttendance(user);
                        break;

                    case "4":
                        TeacherAttendanceSummary(user);
                        break;

                    case "5":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }

        static void ViewPendingAttendance(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== PENDING ATTENDANCE ==========");

            List<AttendanceRecord> pending = ReadAllAttendance()
                .Where(a =>
                    user.TeachesSubject(a.SubjectCode) &&
                    a.VerificationStatus == "Pending")
                .OrderBy(a => a.OccurrenceDate)
                .ToList();

            if (pending.Count == 0)
            {
                Console.WriteLine("\nNo pending attendance submissions.");
                Pause();
                return;
            }

            foreach (AttendanceRecord record in pending)
            {
                Student s = student.OfType<Student>()
                    .FirstOrDefault(x => x.Email.Equals(
                        record.StudentEmail,
                        StringComparison.OrdinalIgnoreCase));

                string studentName = s != null
                    ? s.Name
                    : record.StudentEmail;

                Console.WriteLine("----------------------------------");
                Console.WriteLine("Student: " + studentName);
                Console.WriteLine("Email: " + record.StudentEmail);
                Console.WriteLine("Subject: " + record.SubjectCode);
                Console.WriteLine("Event ID: " + record.EventId);
                Console.WriteLine("Date: " +
                    record.OccurrenceDate.ToString("MMM dd, yyyy"));
                Console.WriteLine("Status: " + record.Status);
                Console.WriteLine("Verification: Pending");
            }

            Console.WriteLine("\nTotal Pending: " + pending.Count);

            Pause();
        }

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
                Console.WriteLine("\nNo pending submissions to verify.");
                Pause();
                return;
            }

            for (int i = 0; i < pending.Count; i++)
            {
                AttendanceRecord record = pending[i];

                Student s = student.OfType<Student>()
                    .FirstOrDefault(x => x.Email.Equals(
                        record.StudentEmail,
                        StringComparison.OrdinalIgnoreCase));

                string studentName = s != null
                    ? s.Name
                    : record.StudentEmail;

                Console.WriteLine("\n[" + (i + 1) + "] " + studentName);
                Console.WriteLine("Subject: " + record.SubjectCode);
                Console.WriteLine("Date: " +
                    record.OccurrenceDate.ToString("MMM dd, yyyy"));
                Console.WriteLine("Event ID: " + record.EventId);
                Console.WriteLine("Status: Pending");
            }

            Console.Write("\nSelect submission to verify: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 ||
                choice > pending.Count)
            {
                Console.WriteLine("Invalid selection!");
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
                    Console.WriteLine("Invalid choice!");
                    Pause();
                    return;
            }

            SaveAllAttendance(records);

            Console.WriteLine("\nAttendance verification completed!");

            Console.WriteLine("Student: " + selected.StudentEmail);
            Console.WriteLine("Final Status: " + selected.Status);
            Console.WriteLine("Verification: " +
                selected.VerificationStatus);

            Pause();
        }

        static void TeacherAttendanceSummary(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== ATTENDANCE SUMMARY ==========");

            List<AttendanceRecord> records = ReadAllAttendance()
                .Where(a =>
                    user.TeachesSubject(a.SubjectCode) &&
                    a.VerificationStatus == "Verified")
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("\nNo verified records available.");
                Pause();
                return;
            }

            foreach (string subject in user.AssignedSubjects)
            {
                List<AttendanceRecord> subjectRecords = records
                    .Where(a => a.SubjectCode.Equals(
                        subject,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                int present = subjectRecords.Count(a =>
                    a.Status == "Present");

                int absent = subjectRecords.Count(a =>
                    a.Status == "Absent");

                int late = subjectRecords.Count(a =>
                    a.Status == "Late");

                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Subject: " + subject);
                Console.WriteLine("Present: " + present);
                Console.WriteLine("Absent: " + absent);
                Console.WriteLine("Late: " + late);
                Console.WriteLine("Total Verified: " +
                    subjectRecords.Count);
            }

            Pause();
        }

        static void ViewVerifiedAttendance(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== VERIFIED ATTENDANCE ==========");

            List<AttendanceRecord> verified = ReadAllAttendance()
                .Where(a =>
                    user.TeachesSubject(a.SubjectCode) &&
                    a.VerificationStatus != "Pending")
                .OrderByDescending(a => a.OccurrenceDate)
                .ToList();

            if (verified.Count == 0)
            {
                Console.WriteLine("\nNo verified attendance records found.");
                Pause();
                return;
            }

            foreach (AttendanceRecord record in verified)
            {
                Student s = student.OfType<Student>()
                    .FirstOrDefault(x => x.Email.Equals(
                        record.StudentEmail,
                        StringComparison.OrdinalIgnoreCase));

                string studentName = s != null
                    ? s.Name
                    : record.StudentEmail;

                Console.WriteLine("----------------------------------");
                Console.WriteLine("Student: " + studentName);
                Console.WriteLine("Subject: " + record.SubjectCode);
                Console.WriteLine("Date: " +
                    record.OccurrenceDate.ToString("MMM dd, yyyy"));
                Console.WriteLine("Status: " + record.Status);
                Console.WriteLine("Verification: " +
                    record.VerificationStatus);
            }

            Pause();
        }

        static void RecordStudentAttendance(Teacher user)
        {
            Console.Clear();

            Console.WriteLine("========== RECORD ATTENDANCE ==========");

            if (user.AssignedSubjects.Count == 0)
            {
                Console.WriteLine("You have no assigned subjects.");
                Pause();
                return;
            }

            // Display assigned subjects
            for (int i = 0; i < user.AssignedSubjects.Count; i++)
            {
                Console.WriteLine("[" + (i + 1) + "] " +
                    user.AssignedSubjects[i]);
            }

            Console.Write("\nSelect Subject: ");

            if (!int.TryParse(Console.ReadLine(), out int subjectChoice) ||
                subjectChoice < 1 ||
                subjectChoice > user.AssignedSubjects.Count)
            {
                Console.WriteLine("Invalid subject selection!");
                Pause();
                return;
            }

            string subjectCode = user.AssignedSubjects[subjectChoice - 1];

            // Find calendar events for this subject
            List<CalendarEvent> events = new List<CalendarEvent>();

            calendarFile.CreateIfMissing();

            foreach (string line in calendarFile.ReadLines())
            {
                string[] p = line.Split('|');

                if (p.Length != 9 || p[0] != "EVENT")
                    continue;

                if (!p[6].Equals(subjectCode,
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!int.TryParse(p[2], out int id) ||
                    !DateTime.TryParse(p[4], out DateTime startDate) ||
                    !DateTime.TryParse(p[8], out DateTime endDate))
                    continue;

                CalendarEvent e = new CalendarEvent(
                    id, p[3], startDate, p[5],
                    p[6], p[7], endDate);

                // Avoid duplicate events from different student calendars
                if (!events.Any(x =>
                    x.Title == e.Title &&
                    x.StartDate == e.StartDate &&
                    x.Time == e.Time &&
                    x.SubjectCode == e.SubjectCode))
                {
                    events.Add(e);
                }
            }

            if (events.Count == 0)
            {
                Console.WriteLine("\nNo calendar events found for " +
                    subjectCode + ".");
                Console.WriteLine("Create a calendar event first.");
                Pause();
                return;
            }

            Console.WriteLine("\n--- Available Events ---");

            for (int i = 0; i < events.Count; i++)
            {
                Console.WriteLine(
                    "[" + (i + 1) + "] " +
                    events[i].Title +
                    " | " + events[i].StartDate.ToString("MMM dd, yyyy") +
                    " | " + events[i].Time);
            }

            Console.Write("\nSelect Event: ");

            if (!int.TryParse(Console.ReadLine(), out int eventChoice) ||
                eventChoice < 1 ||
                eventChoice > events.Count)
            {
                Console.WriteLine("Invalid event selection!");
                Pause();
                return;
            }

            CalendarEvent selectedEvent = events[eventChoice - 1];

            // Find students enrolled in the selected subject
            List<string> enrolledEmails = new List<string>();

            tasksFile.CreateIfMissing();

            foreach (string line in tasksFile.ReadLines())
            {
                string[] p = line.Split('|');

                if (p.Length == 5 &&
                    p[0] == "SUBJECT" &&
                    p[2].Equals(subjectCode,
                        StringComparison.OrdinalIgnoreCase))
                {
                    if (!enrolledEmails.Contains(p[1],
                        StringComparer.OrdinalIgnoreCase))
                    {
                        enrolledEmails.Add(p[1]);
                    }
                }
            }

            List<Student> roster = student
                .OfType<Student>()
                .Where(s => enrolledEmails.Contains(
                    s.Email, StringComparer.OrdinalIgnoreCase))
                .OrderBy(s => s.Name)
                .ToList();

            if (roster.Count == 0)
            {
                Console.WriteLine("\nNo students enrolled in this subject.");
                Pause();
                return;
            }

            // Load all existing attendance records
            List<AttendanceRecord> records = ReadAllAttendance();

            Console.WriteLine("\n========== STUDENT ATTENDANCE ==========");
            Console.WriteLine("Subject: " + subjectCode);
            Console.WriteLine("Event: " + selectedEvent.Title);
            Console.WriteLine("Date: " +
                selectedEvent.StartDate.ToString("MMM dd, yyyy"));

            foreach (Student s in roster)
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Student: " + s.Name);
                Console.WriteLine("Email: " + s.Email);

                Console.WriteLine("[1] Present");
                Console.WriteLine("[2] Absent");
                Console.WriteLine("[3] Late");

                Console.Write("Attendance Status: ");

                string statusChoice = Console.ReadLine();

                string status = "";

                switch (statusChoice)
                {
                    case "1":
                        status = "Present";
                        break;

                    case "2":
                        status = "Absent";
                        break;

                    case "3":
                        status = "Late";
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Student skipped.");
                        continue;
                }

                // Update existing record instead of creating duplicates
                AttendanceRecord existing = records.FirstOrDefault(a =>
                    a.EventId == selectedEvent.Id &&
                    a.StudentEmail.Equals(s.Email,
                        StringComparison.OrdinalIgnoreCase) &&
                    a.SubjectCode.Equals(subjectCode,
                        StringComparison.OrdinalIgnoreCase) &&
                    a.OccurrenceDate == selectedEvent.StartDate);

                if (existing != null)
                    records.Remove(existing);

                records.Add(new AttendanceRecord(
                    s.Email,
                    selectedEvent.Id,
                    subjectCode,
                    selectedEvent.StartDate,
                    status
                ));

                Console.WriteLine("Attendance recorded: " + status);
            }

            // Save all attendance records
            SaveAllAttendance(records);

            Console.WriteLine("\nAttendance saved successfully!");

            Pause();
        }

        //===============[Methods for handling text files]============================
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
        static void LoadTeachers(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            string[] lines = file.ReadLines();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                // Format: email|password|name|assignedSubjects
                if (parts.Length == 4)
                {
                    string email = parts[0].Trim();
                    string pass = parts[1].Trim();
                    string name = parts[2].Trim();

                    // Separate subjects using commas
                    List<string> assignedSubjects = parts[3]
                        .Split(',')
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Select(s => s.Trim())
                        .ToList();

                    if (email != "" && pass != "" && name != "")
                    {
                        list.Add(new Teacher(
                            email,
                            pass,
                            name,
                            assignedSubjects
                        ));
                    }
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
                    parts[0].Equals(user.Email, StringComparison.OrdinalIgnoreCase))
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

        //===============[Methods for Student: Task Tracker]============================
        static void LoadTasks(Student user)
        {
            tasksFile.CreateIfMissing();

            string[] lines = tasksFile.ReadLines();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length < 2 || parts[1] != user.Email)
                    continue;

                // LOAD SUBJECT
                if (parts[0] == "SUBJECT" && parts.Length == 5)
                {
                    Subject subject = new Subject(
                        parts[2],
                        parts[3],
                        parts[4]
                    );

                    tracker.LoadSubject(subject);
                }

                // LOAD TASK
                else if (parts[0] == "TASK" && parts.Length == 8)
                {
                    if (int.TryParse(parts[2], out int id) &&
                        DateTime.TryParse(parts[4], out DateTime deadline) &&
                        int.TryParse(parts[6], out int points))
                    {
                        TaskItem task = new TaskItem(
                            id,
                            parts[3],
                            deadline,
                            parts[5],
                            points
                        );

                        if (parts[7] == "1")
                            task.MarkComplete();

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
                    lines.Add(line);
            }

            foreach (Subject s in tracker.GetSubjects())
            {
                lines.Add("SUBJECT|" + user.Email + "|" +
                    s.CourseCode + "|" + s.Name + "|" +
                    s.TeacherName);
            }

            foreach (TaskItem t in tracker.GetTasks())
            {
                lines.Add("TASK|" + user.Email + "|" +
                    t.Id + "|" + t.Title + "|" +
                    t.Deadline.ToString("yyyy-MM-dd") + "|" +
                    t.SubjectCode + "|" + t.Points + "|" +
                    (t.IsCompleted ? "1" : "0"));
            }

            tasksFile.WriteLines(lines.ToArray());
        }

        
        //===============[Methods for Student: Calendar]============================
        static void LoadCalendarEvents(Student user)
        {
            calendarFile.CreateIfMissing();

            string[] lines = calendarFile.ReadLines();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length != 9)
                    continue;

                if (parts[0] != "EVENT" ||
                    parts[1] != user.Email)
                    continue;

                if (!int.TryParse(parts[2], out int id))
                    continue;

                if (!DateTime.TryParse(parts[4], out DateTime startDate))
                    continue;

                if (!DateTime.TryParse(parts[8], out DateTime endDate))
                    continue;

                CalendarEvent newEvent = new CalendarEvent(
                    id,
                    parts[3],
                    startDate,
                    parts[5],
                    parts[6],
                    parts[7],
                    endDate
                );

                calendarManager.AddEvent(newEvent);
            }
        }
        static void SaveCalendarEvents(Student studentUser)
        {
            calendarFile.CreateIfMissing();

            List<string> lines = new List<string>();

            // Keep other students' existing calendar events
            foreach (string line in calendarFile.ReadLines())
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length > 1 && parts[1] != studentUser.Email)
                {
                    lines.Add(line);
                }
            }

            // Save the current student's calendar events
            foreach (CalendarEvent e in calendarManager.GetAllEvents())
            {
                string line =
                    "EVENT|" +
                    studentUser.Email + "|" +
                    e.Id + "|" +
                    e.Title + "|" +
                    e.StartDate.ToString("yyyy-MM-dd") + "|" +
                    e.Time + "|" +
                    e.SubjectCode + "|" +
                    e.Recurrence + "|" +
                    e.EndDate.ToString("yyyy-MM-dd");

                lines.Add(line);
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

                if (p.Length != 5 && p.Length != 6)
                    continue;

                if (!int.TryParse(p[0], out int eventId) ||
                    !DateTime.TryParse(p[3], out DateTime date))
                    continue;

                string status = p[4].Trim();

                // Old records are treated as previously verified.
                string verificationStatus = p.Length == 6
                    ? p[5].Trim()
                    : (status.Equals("Pending",
                        StringComparison.OrdinalIgnoreCase)
                        ? "Pending"
                        : "Verified");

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
                string line =
                    record.EventId + "|" +
                    record.StudentEmail + "|" +
                    record.SubjectCode + "|" +
                    record.OccurrenceDate.ToString("yyyy-MM-dd") + "|" +
                    record.Status + "|" +
                    record.VerificationStatus;

                lines.Add(line);
            }

            attendanceFile.WriteLines(lines.ToArray());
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
        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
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
