using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Calendar
{
    internal class CalendarEvent
    {
        public string Title { get; private set; }
        public DateTime Date { get; private set; }
        public string Time { get; private set; }
        public string Category { get; private set; }
        public bool IsAttended { get; private set; }

        public CalendarEvent(string title, DateTime date,
            string time, string category, bool isAttended = false)
        {
            Title = title;
            Date = date.Date;
            Time = time;
            Category = category;
            IsAttended = isAttended;
        }

        public void UpdateEvent(string title, DateTime date,
            string time, string category)
        {
            Title = title;
            Date = date.Date;
            Time = time;
            Category = category;
        }

        public void UpdateAttendance(bool attended)
        {
            IsAttended = attended;
        }
    }
    internal class CalendarManager
    {
        private List<CalendarEvent> events = new List<CalendarEvent>();

        public int TotalEvents
        {
            get { return events.Count; }
        }

        // ADD EVENT
        public void AddEvent(CalendarEvent newEvent)
        {
            events.Add(newEvent);
        }

        // GET EVENTS ON A SPECIFIC DATE
        public List<CalendarEvent> GetEventsOn(DateTime date)
        {
            return events
                .Where(e => e.Date.Date == date.Date)
                .OrderBy(e => DateTime.Parse(e.Time))
                .ToList();
        }

        // GET ALL EVENTS
        public List<CalendarEvent> GetAllEvents()
        {
            return events
                .OrderBy(e => e.Date)
                .ThenBy(e => DateTime.Parse(e.Time))
                .ToList();
        }

        // CHECK IF DATE HAS EVENTS
        public bool HasEvents(DateTime date)
        {
            return events.Any(e => e.Date.Date == date.Date);
        }

        // DELETE EVENT
        public bool DeleteEvent(DateTime date, int index)
        {
            List<CalendarEvent> selectedEvents = GetEventsOn(date);

            if (index < 1 || index > selectedEvents.Count)
            {
                return false;
            }

            events.Remove(selectedEvents[index - 1]);
            return true;
        }

        // EDIT EVENT
        public bool EditEvent(CalendarEvent selectedEvent,
            string title, DateTime date, string time, string category)
        {
            if (!events.Contains(selectedEvent))
                return false;

            selectedEvent.UpdateEvent(title, date, time, category);

            return true;
        }

        // UPDATE ATTENDANCE
        public bool UpdateEventAttendance(CalendarEvent selectedEvent,
            bool attended)
        {
            if (!events.Contains(selectedEvent))
                return false;

            selectedEvent.UpdateAttendance(attended);

            return true;
        }
    }
    internal class CalendarDisplay
    {
        // CALENDAR COLORS
        private ConsoleColor calendarBackground = ConsoleColor.Black;
        private ConsoleColor calendarText = ConsoleColor.Gray;
        private ConsoleColor selectedBackground = ConsoleColor.DarkBlue;
        private ConsoleColor selectedText = ConsoleColor.White;
        private ConsoleColor todayColor = ConsoleColor.Green;
        private ConsoleColor eventColor = ConsoleColor.Yellow;
        private ConsoleColor titleColor = ConsoleColor.Cyan;

        // DISPLAY CALENDAR
        public void DisplayCalendar(DateTime selectedDate, CalendarManager manager)
        {
            DateTime firstDay = new DateTime(
                selectedDate.Year,
                selectedDate.Month,
                1
            );

            int startDay = (int)firstDay.DayOfWeek;

            int daysInMonth = DateTime.DaysInMonth(
                selectedDate.Year,
                selectedDate.Month
            );

            Console.ForegroundColor = titleColor;

            Console.WriteLine("========================================");
            Console.WriteLine("          INTERACTIVE CALENDAR");
            Console.WriteLine("========================================");

            Console.ForegroundColor = calendarText;

            Console.WriteLine(
                "Today: " + DateTime.Today.ToString("MMMM dd, yyyy")
            );

            Console.WriteLine("Total Events: " + manager.TotalEvents);

            Console.ForegroundColor = titleColor;

            Console.WriteLine("\n          " +
                selectedDate.ToString("MMMM yyyy"));

            Console.ForegroundColor = calendarText;

            Console.WriteLine(
                "  Sun   Mon   Tue   Wed   Thu   Fri   Sat"
            );

            for (int i = 0; i < startDay; i++)
            {
                Console.Write("      ");
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = new DateTime(
                    selectedDate.Year,
                    selectedDate.Month,
                    day
                );

                bool hasEvent = manager.HasEvents(date);

                Console.BackgroundColor = calendarBackground;
                Console.ForegroundColor = calendarText;

                if (date.Date == selectedDate.Date)
                {
                    Console.BackgroundColor = selectedBackground;
                    Console.ForegroundColor = selectedText;
                }
                else if (date.Date == DateTime.Today)
                {
                    Console.ForegroundColor = todayColor;
                }
                else if (hasEvent)
                {
                    Console.ForegroundColor = eventColor;
                }

                Console.Write("{0,5}", day);

                Console.BackgroundColor = calendarBackground;
                Console.ForegroundColor = calendarText;

                Console.Write(" ");

                if ((day + startDay) % 7 == 0)
                {
                    Console.WriteLine();
                }
            }

            Console.BackgroundColor = calendarBackground;
            Console.ForegroundColor = calendarText;

            Console.WriteLine("\n\n========================================");

            Console.ForegroundColor = todayColor;

            Console.WriteLine(
                "Selected Date: " +
                selectedDate.ToString("MMMM dd, yyyy")
            );

            Console.ForegroundColor = calendarText;

            Console.WriteLine("\n========== KEYBOARD CONTROLS ==========");

            Console.WriteLine("[LEFT]    Previous Day");
            Console.WriteLine("[RIGHT]   Next Day");
            Console.WriteLine("[UP]      Previous Week");
            Console.WriteLine("[DOWN]    Next Week");
            Console.WriteLine("[ENTER]   View Selected Date Events");
            Console.WriteLine("[A]       Add Event");
            Console.WriteLine("[V]       View All Events");
            Console.WriteLine("[D]       Delete Event");
            Console.WriteLine("[T]       Go To Today");
            Console.WriteLine("[C]       Customize Colors");
            Console.WriteLine("[ESC]     Exit");

            Console.WriteLine("\n========================================");

            Console.ResetColor();
        }

        // CUSTOMIZE COLORS
        public void CustomizeColors()
        {
            while (true)
            {
                ClearScreen();

                Console.ForegroundColor = titleColor;

                Console.WriteLine("========================================");
                Console.WriteLine("       CALENDAR COLOR SETTINGS");
                Console.WriteLine("========================================");

                Console.ResetColor();

                Console.WriteLine("\n[1] Calendar Background");
                Console.WriteLine("[2] Calendar Text");
                Console.WriteLine("[3] Selected Date Background");
                Console.WriteLine("[4] Selected Date Text");
                Console.WriteLine("[5] Today's Date");
                Console.WriteLine("[6] Event Dates");
                Console.WriteLine("[7] Calendar Title");
                Console.WriteLine("[0] Back to Calendar");
                Console.WriteLine("[E] Edit Event");
                Console.WriteLine("[U] Update Attendance");

                Console.Write("\nSelect option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        calendarBackground = ChooseColor();
                        break;

                    case "2":
                        calendarText = ChooseColor();
                        break;

                    case "3":
                        selectedBackground = ChooseColor();
                        break;

                    case "4":
                        selectedText = ChooseColor();
                        break;

                    case "5":
                        todayColor = ChooseColor();
                        break;

                    case "6":
                        eventColor = ChooseColor();
                        break;

                    case "7":
                        titleColor = ChooseColor();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option!");
                        Pause();
                        break;
                }
            }
        }

        // CHOOSE COLOR
        private ConsoleColor ChooseColor()
        {
            ConsoleColor[] colors =
                (ConsoleColor[])Enum.GetValues(typeof(ConsoleColor));

            ClearScreen();

            Console.WriteLine("========== AVAILABLE COLORS ==========");

            for (int i = 0; i < colors.Length; i++)
            {
                Console.ForegroundColor = colors[i];

                Console.WriteLine($"{i + 1}. {colors[i]}");
            }

            Console.ResetColor();

            Console.Write("\nChoose color number (1-16): ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice >= 1 && choice <= colors.Length)
                {
                    Console.WriteLine("\nColor successfully changed!");
                    Pause();

                    return colors[choice - 1];
                }
            }

            Console.WriteLine("\nInvalid color selection!");
            Pause();

            return calendarText;
        }

        // CLEAR SCREEN
        private void ClearScreen()
        {
            Console.BackgroundColor = calendarBackground;
            Console.Clear();
        }

        // PAUSE
        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }
    internal class CalendarFileManager
    {
        private string filePath;

        public CalendarFileManager(string filePath)
        {
            this.filePath = filePath;

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "");
            }
        }
        // SAVE EVENT
        public void SaveEvents(List<CalendarEvent> events)
        {
            List<string> lines = new List<string>();

            foreach (CalendarEvent e in events)
            {
                string title = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(e.Title));

                string date = e.Date.ToString("yyyy-MM-dd");

                string time = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(e.Time));

                string category = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(e.Category));

                string attended = e.IsAttended.ToString();

                lines.Add(title + "|" + date + "|" +
                    time + "|" + category + "|" + attended);
            }

            File.WriteAllLines(filePath, lines);
        }

        public List<CalendarEvent> LoadEvents()
        {
            List<CalendarEvent> loadedEvents = new List<CalendarEvent>();

            if (!File.Exists(filePath))
                return loadedEvents;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    string[] parts = line.Split('|');

                    if (parts.Length != 4 && parts.Length != 5)
                        continue;

                    string title = Encoding.UTF8.GetString(
                        Convert.FromBase64String(parts[0]));

                    if (!DateTime.TryParseExact(
                        parts[1],
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime date))
                        continue;

                    string time = Encoding.UTF8.GetString(
                        Convert.FromBase64String(parts[2]));

                    string category = Encoding.UTF8.GetString(
                        Convert.FromBase64String(parts[3]));

                    bool attended = false;

                    if (parts.Length == 5)
                        bool.TryParse(parts[4], out attended);

                    loadedEvents.Add(new CalendarEvent(
                        title, date, time, category, attended));
                }
                catch (FormatException)
                {
                    continue;
                }
            }

            return loadedEvents;
        }
    }
    internal class CalendarProgram
    {
        private static CalendarManager manager = new CalendarManager();
        private static CalendarDisplay display = new CalendarDisplay();
        private static DateTime selectedDate = DateTime.Today;

        private static CalendarFileManager fileManager =
            new CalendarFileManager("calendarEvents.txt");

        // MAIN CALENDAR METHOD
        public static void RunCalendar()
        {
            // LOAD SAVED EVENTS
            List<CalendarEvent> savedEvents = fileManager.LoadEvents();

            foreach (CalendarEvent e in savedEvents)
            {
                manager.AddEvent(e);
            }

            while (true)
            {
                Console.Clear();

                display.DisplayCalendar(selectedDate, manager);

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
                        ViewEvents();
                        break;

                    case ConsoleKey.A:
                        AddEvent();
                        break;

                    case ConsoleKey.V:
                        ViewAllEvents();
                        break;

                    case ConsoleKey.D:
                        DeleteEvent();
                        break;

                    case ConsoleKey.T:
                        selectedDate = DateTime.Today;
                        break;

                    case ConsoleKey.C:
                        display.CustomizeColors();
                        break;

                    case ConsoleKey.E:
                        EditEvent();
                        break;

                    case ConsoleKey.U:
                        UpdateAttendance();
                        break;

                    case ConsoleKey.Escape:
                        Console.ResetColor();
                        Console.Clear();

                        Console.WriteLine(
                            "Thank you for using Calendar App!"
                        );

                        return;
                }
            }
        }


        // ADD EVENT WITH RECURRING OPTION
        static void AddEvent()
        {
            Console.Clear();

            Console.WriteLine("========== ADD EVENT ==========");

            DateTime date = selectedDate;

            Console.WriteLine("\nSelected Calendar Date: " +
                date.ToString("MMMM dd, yyyy"));

            Console.Write("\nEvent Title: ");
            string title = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Event title cannot be empty!");
                Pause();
                return;
            }

            Console.WriteLine("\nUse selected calendar date?");
            Console.WriteLine("[1] Yes");
            Console.WriteLine("[2] Choose another date");

            Console.Write("\nChoice: ");
            string dateChoice = Console.ReadLine() ?? "";

            if (dateChoice == "2")
            {
                Console.Write("Enter Event Date (MM/dd/yyyy): ");

                if (!DateTime.TryParse(Console.ReadLine(), out date))
                {
                    Console.WriteLine("Invalid date!");
                    Pause();
                    return;
                }
            }
            else if (dateChoice != "1")
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            Console.Write("\nEvent Time (hh:mm AM/PM): ");
            string timeInput = Console.ReadLine() ?? "";

            if (!DateTime.TryParse(timeInput, out DateTime parsedTime))
            {
                Console.WriteLine("Invalid time!");
                Pause();
                return;
            }

            Console.Write("Category (Personal/Work/Study): ");
            string category = Console.ReadLine() ?? "Personal";

            if (string.IsNullOrWhiteSpace(category))
                category = "Personal";

            // RECURRING OPTIONS
            Console.WriteLine("\n========== RECURRING EVENT ==========");
            Console.WriteLine("[1] Does not repeat");
            Console.WriteLine("[2] Daily");
            Console.WriteLine("[3] Weekly");
            Console.WriteLine("[4] Monthly");
            Console.WriteLine("[5] Yearly");

            Console.Write("\nSelect recurrence: ");

            if (!int.TryParse(Console.ReadLine(), out int repeatChoice) ||
                repeatChoice < 1 || repeatChoice > 5)
            {
                Console.WriteLine("Invalid recurrence selection!");
                Pause();
                return;
            }

            DateTime endDate = date;

            if (repeatChoice != 1)
            {
                Console.Write("\nRepeat Until (MM/dd/yyyy): ");

                if (!DateTime.TryParse(Console.ReadLine(), out endDate))
                {
                    Console.WriteLine("Invalid end date!");
                    Pause();
                    return;
                }

                endDate = endDate.Date;

                if (endDate < date.Date)
                {
                    Console.WriteLine("End date cannot be before event date!");
                    Pause();
                    return;
                }

                if (endDate > date.Date.AddYears(10))
                {
                    Console.WriteLine("Maximum recurrence period is 10 years!");
                    Pause();
                    return;
                }
            }

            int count = 0;

            // GENERATE EVENT OCCURRENCES
            for (int i = 0; i < 5000; i++)
            {
                DateTime occurrenceDate;

                switch (repeatChoice)
                {
                    case 1:
                        occurrenceDate = date;
                        break;

                    case 2:
                        occurrenceDate = date.AddDays(i);
                        break;

                    case 3:
                        occurrenceDate = date.AddDays(i * 7);
                        break;

                    case 4:
                        occurrenceDate = date.AddMonths(i);
                        break;

                    case 5:
                        occurrenceDate = date.AddYears(i);
                        break;

                    default:
                        return;
                }

                if (occurrenceDate.Date > endDate.Date)
                    break;

                CalendarEvent newEvent = new CalendarEvent(
                    title,
                    occurrenceDate,
                    parsedTime.ToString("hh:mm tt"),
                    category
                );

                manager.AddEvent(newEvent);
                count++;

                if (repeatChoice == 1)
                    break;
            }

            // SAVE ALL GENERATED EVENTS
            fileManager.SaveEvents(manager.GetAllEvents());

            Console.WriteLine("\nEvent(s) added successfully!");
            Console.WriteLine("Total occurrences created: " + count);

            Pause();
        }

        // VIEW EVENTS ON SELECTED DATE
        static void ViewEvents()
        {
            Console.Clear();

            Console.WriteLine("========== DAILY SCHEDULE ==========");

            Console.WriteLine(
                "Date: " + selectedDate.ToString("MMMM dd, yyyy")
            );

            List<CalendarEvent> selectedEvents =
                manager.GetEventsOn(selectedDate);

            if (selectedEvents.Count == 0)
            {
                Console.WriteLine("\nNo events scheduled.");
            }
            else
            {
                foreach (CalendarEvent e in selectedEvents)
                {
                    Console.WriteLine("\n--------------------------");
                    Console.WriteLine("Time: " + e.Time);
                    Console.WriteLine("Event: " + e.Title);
                    Console.WriteLine("Category: " + e.Category);
                }
            }

            Console.WriteLine("\nTotal Events: " + selectedEvents.Count);

            Pause();
        }

        static void ViewAllEvents()
        {
            Console.Clear();

            Console.WriteLine("========== ALL EVENTS ==========");

            List<CalendarEvent> sortedEvents = manager.GetAllEvents();

            if (sortedEvents.Count == 0)
            {
                Console.WriteLine("No events available.");
            }
            else
            {
                foreach (CalendarEvent e in sortedEvents)
                {
                    Console.WriteLine("\n------------------------------");

                    Console.WriteLine("Date: " +
                        e.Date.ToString("MM/dd/yyyy"));

                    Console.WriteLine("Time: " + e.Time);

                    Console.WriteLine("Event: " + e.Title);

                    Console.WriteLine("Category: " + e.Category);

                    Console.WriteLine("Attendance: " +
                        (e.IsAttended ? "Attended" : "Not Attended"));
                }
            }

            Pause();
        }

        // DELETE EVENT
        static void DeleteEvent()
        {
            Console.Clear();

            Console.WriteLine("========== DELETE EVENT ==========");

            List<CalendarEvent> selectedEvents =
                manager.GetEventsOn(selectedDate);

            if (selectedEvents.Count == 0)
            {
                Console.WriteLine("No events on this date.");
                Pause();
                return;
            }

            for (int i = 0; i < selectedEvents.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {selectedEvents[i].Time} - " +
                    selectedEvents[i].Title
                );
            }

            Console.Write("\nEnter event number to delete: ");

            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (manager.DeleteEvent(selectedDate, index))
                {
                    fileManager.SaveEvents(manager.GetAllEvents());

                    Console.WriteLine("\nEvent deleted successfully!");
                }
                else
                {
                    Console.WriteLine("\nInvalid selection!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid selection!");
            }

            Pause();
        }

        // EDIT EVENT
        static void EditEvent()
        {
            Console.Clear();

            Console.WriteLine("========== EDIT EVENT ==========");

            List<CalendarEvent> selectedEvents =
                manager.GetEventsOn(selectedDate);

            if (selectedEvents.Count == 0)
            {
                Console.WriteLine("No events available on this date.");
                Pause();
                return;
            }

            for (int i = 0; i < selectedEvents.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {selectedEvents[i].Time} - " +
                    selectedEvents[i].Title);
            }

            Console.Write("\nEnter event number to edit: ");

            if (!int.TryParse(Console.ReadLine(), out int index) ||
                index < 1 || index > selectedEvents.Count)
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            CalendarEvent selectedEvent = selectedEvents[index - 1];

            Console.Write("\nNew Title (Enter to keep current): ");
            string title = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title))
                title = selectedEvent.Title;

            Console.Write("New Date (MM/dd/yyyy) (Enter to keep current): ");
            string dateInput = Console.ReadLine() ?? "";

            DateTime date = selectedEvent.Date;

            if (!string.IsNullOrWhiteSpace(dateInput))
            {
                if (!DateTime.TryParse(dateInput, out date))
                {
                    Console.WriteLine("Invalid date!");
                    Pause();
                    return;
                }
            }

            Console.Write("New Time (Enter to keep current): ");
            string timeInput = Console.ReadLine() ?? "";

            string time = selectedEvent.Time;

            if (!string.IsNullOrWhiteSpace(timeInput))
            {
                if (!DateTime.TryParse(timeInput, out DateTime parsedTime))
                {
                    Console.WriteLine("Invalid time!");
                    Pause();
                    return;
                }

                time = parsedTime.ToString("hh:mm tt");
            }

            Console.Write("New Category (Enter to keep current): ");
            string categoryInput = Console.ReadLine() ?? "";

            string category = string.IsNullOrWhiteSpace(categoryInput)
                ? selectedEvent.Category
                : categoryInput;

            manager.EditEvent(
                selectedEvent,
                title,
                date,
                time,
                category
            );

            fileManager.SaveEvents(manager.GetAllEvents());

            Console.WriteLine("\nEvent updated successfully!");

            Pause();
        }
        // UPDATE EVENT ATTENDANCE
        static void UpdateAttendance()
        {
            Console.Clear();

            Console.WriteLine("========== EVENT ATTENDANCE ==========");

            List<CalendarEvent> selectedEvents =
                manager.GetEventsOn(selectedDate);

            if (selectedEvents.Count == 0)
            {
                Console.WriteLine("No events available on this date.");
                Pause();
                return;
            }

            for (int i = 0; i < selectedEvents.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {selectedEvents[i].Title} | " +
                    $"{selectedEvents[i].Time} | " +
                    $"Status: {(selectedEvents[i].IsAttended ? "Attended" : "Not Attended")}"
                );
            }

            Console.Write("\nSelect event number: ");

            if (!int.TryParse(Console.ReadLine(), out int index) ||
                index < 1 || index > selectedEvents.Count)
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            CalendarEvent selectedEvent = selectedEvents[index - 1];

            Console.WriteLine("\nEvent: " + selectedEvent.Title);

            Console.WriteLine("\n[1] Attended");
            Console.WriteLine("[2] Not Attended");

            Console.Write("\nUpdate attendance: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                manager.UpdateEventAttendance(selectedEvent, true);
            }
            else if (choice == "2")
            {
                manager.UpdateEventAttendance(selectedEvent, false);
            }
            else
            {
                Console.WriteLine("Invalid selection!");
                Pause();
                return;
            }

            fileManager.SaveEvents(manager.GetAllEvents());

            Console.WriteLine("\nAttendance updated successfully!");

            Pause();
        }
        // PAUSE
        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CalendarProgram.RunCalendar();
        }
    }
}
