using System;

class Program
{
    static void Main()
    {
        Console.CursorVisible = false;
        DateTime today = DateTime.Today;
        DateTime currentView = new DateTime(today.Year, today.Month, 1);

        while (true)
        {
            Console.Clear();
            int highlightDay = (currentView.Year == today.Year && currentView.Month == today.Month)
                ? today.Day
                : -1;

            PrintCalendar(currentView.Year, currentView.Month, highlightDay);

            Console.WriteLine("Controls:");
            Console.WriteLine("  [← / →] Previous / Next Month");
            Console.WriteLine("  [↑ / ↓] Previous / Next Year");
            Console.WriteLine("  [T]     Jump to Today");
            Console.WriteLine("  [Esc]   Exit");

            ConsoleKey key = Console.ReadKey(intercept: true).Key;

            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    currentView = currentView.AddMonths(-1);
                    break;
                case ConsoleKey.RightArrow:
                    currentView = currentView.AddMonths(1);
                    break;
                case ConsoleKey.UpArrow:
                    currentView = currentView.AddYears(-1);
                    break;
                case ConsoleKey.DownArrow:
                    currentView = currentView.AddYears(1);
                    break;
                case ConsoleKey.T:
                    currentView = new DateTime(today.Year, today.Month, 1);
                    break;
                case ConsoleKey.Escape:
                    Console.CursorVisible = true;
                    return;
            }
        }
    }

    static void PrintCalendar(int year, int month, int highlightDay)
    {
        DateTime firstDayOfMonth = new DateTime(year, month, 1);
        int daysInMonth = DateTime.DaysInMonth(year, month);
        int startDayOfWeek = (int)firstDayOfMonth.DayOfWeek;

        Console.WriteLine($"\n     {firstDayOfMonth:MMMM yyyy}");
        Console.WriteLine(" Su Mo Tu We Th Fr Sa");

        for (int i = 0; i < startDayOfWeek; i++)
        {
            Console.Write("   ");
        }

        for (int day = 1; day <= daysInMonth; day++)
        {
            if (day == highlightDay)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"{day,3}");
                Console.ResetColor();
            }
            else
            {
                Console.Write($"{day,3}");
            }

            if ((startDayOfWeek + day) % 7 == 0)
            {
                Console.WriteLine();
            }
        }
        Console.WriteLine("\n");
    }
}