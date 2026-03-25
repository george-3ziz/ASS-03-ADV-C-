using System;
using System.Collections.Generic;
using System.Linq; 

namespace AdvancedCollectionsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager
            Console.WriteLine("===== EXERCISE 1: STUDENT GRADE MANAGER =====");

            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            Console.WriteLine($"Count: {grades.Count}, First: {grades[0]}, Last: {grades[grades.Count - 1]}");

            grades.Sort(); // ترتيب تصاعدي
            Console.WriteLine("Sorted: " + string.Join(", ", grades));

            // أول درجة فوق الـ 90
            int above90 = -1;
            foreach (var g in grades) if (g > 90) { above90 = g; break; }
            Console.WriteLine($"First above 90: {above90}");

            // الدرجات الراسبة (أقل من 75)
            List<int> failing = new List<int>();
            foreach (var g in grades) if (g < 75) failing.Add(g);
            Console.WriteLine("Failing: " + string.Join(", ", failing));

            // مسح الراسبين (Loop عكسي للأمان)
            for (int i = grades.Count - 1; i >= 0; i--)
            {
                if (grades[i] < 75) grades.RemoveAt(i);
            }

            Console.WriteLine($"Contains 100? {grades.Contains(100)}");

            // تحويل لنصوص
            List<string> gradeStrings = new List<string>();
            foreach (var g in grades) gradeStrings.Add($"Grade: {g}");
            Console.WriteLine("Labels: " + string.Join(" | ", gradeStrings));
            #endregion

            Console.WriteLine("\n" + new string('=', 40) + "\n");

            #region Exercise 2: Leaderboard
            Console.WriteLine("===== EXERCISE 2: LEADERBOARD =====");

            SortedList<int, string> leaderboard = new SortedList<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            foreach (var entry in leaderboard)
                Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");

            Console.WriteLine($"First Key: {leaderboard.Keys[0]}, First Value: {leaderboard.Values[0]}");
            Console.WriteLine($"Score 500 exists? {leaderboard.ContainsKey(500)}");

            if (leaderboard.TryGetValue(999, out string p999)) Console.WriteLine($"999: {p999}");
            else Console.WriteLine("999: Not Found (Safe Check)");

            leaderboard.Remove(200);
            Console.WriteLine("Leaderboard after removing 200:");
            foreach (var entry in leaderboard) Console.WriteLine($"{entry.Key}: {entry.Value}");
            #endregion

            Console.WriteLine("\n" + new string('=', 40) + "\n");

            #region Exercise 3: Phone Book
            Console.WriteLine("===== EXERCISE 3: PHONE BOOK =====");

            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "George", "0123" }, { "Ahmed", "0111" }, { "Sara", "0100" }, { "Mona", "0155" }
            };

            phoneBook["John"] = "0122"; // Add or Update

            try { phoneBook.Add("George", "0000"); }
            catch (ArgumentException ex) { Console.WriteLine($"Add Error: {ex.Message}"); }

            bool tryAddResult = phoneBook.TryAdd("Ahmed", "0000");
            Console.WriteLine($"TryAdd 'Ahmed' Succeeded? {tryAddResult}");

            if (!phoneBook.TryGetValue("Mariam", out string num)) num = "Not Found";
            Console.WriteLine($"Mariam: {num}");

            Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
            #endregion

            Console.WriteLine("\n" + new string('=', 40) + "\n");

            #region Exercise 4: Unique Email Validator
            Console.WriteLine("===== EXERCISE 4: EMAIL VALIDATOR & SETS =====");

            // HashSet بـ Case-Insensitive عشان ميهتمش بالحروف الكبيرة والصغيرة
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // السؤال: ليه الـ Count هيطلع 2؟
            // الإجابة: لأننا استخدمنا OrdinalIgnoreCase، فالـ HashSet اعتبر ahmed هي AHMED ومسح المكرر.
            Console.WriteLine($"Emails Stored: {emails.Count}");

            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // IsSubsetOf
            Console.WriteLine($"Is {{1,2}} subset of A? {new HashSet<int> { 1, 2 }.IsSubsetOf(setA)}");

            // عمليات المجموعات (Set Operations)
            HashSet<int> union = new HashSet<int>(setA); union.UnionWith(setB);
            Console.WriteLine("Union (A + B): " + string.Join(",", union));

            HashSet<int> intersect = new HashSet<int>(setA); intersect.IntersectWith(setB);
            Console.WriteLine("Intersect (Common): " + string.Join(",", intersect));

            HashSet<int> except = new HashSet<int>(setA); except.ExceptWith(setB);
            Console.WriteLine("Except (In A not B): " + string.Join(",", except));
            #endregion

            Console.WriteLine("\n" + new string('=', 40) + "\n");

            #region Exercise 5: Print Queue Simulator (FIFO)
            Console.WriteLine("===== EXERCISE 5: PRINT QUEUE (FIFO) =====");

            Queue<string> printerQueue = new Queue<string>();
            printerQueue.Enqueue("Report.pdf");
            printerQueue.Enqueue("Invoice.pdf");
            printerQueue.Enqueue("Letter.docx");
            printerQueue.Enqueue("Resume.pdf");
            printerQueue.Enqueue("Photo.jpg");

            Console.WriteLine($"Queue Count: {printerQueue.Count}");
            Console.WriteLine($"Next in line (Peek): {printerQueue.Peek()}");

            while (printerQueue.Count > 0)
            {
                Console.WriteLine($"Printing: {printerQueue.Dequeue()}");
            }

            // TryDequeue على queue فاضية
            bool canDequeue = printerQueue.TryDequeue(out string doc);
            Console.WriteLine($"Can dequeue from empty? {canDequeue}");
            #endregion

            Console.WriteLine("\n" + new string('=', 40) + "\n");

            #region Exercise 6: Browser History (LIFO)
            Console.WriteLine("===== EXERCISE 6: BROWSER HISTORY (LIFO) =====");

            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine($"Current Page (Peek): {history.Peek()}");

            Console.WriteLine("Pressing BACK 3 times:");
            for (int i = 0; i < 3; i++) Console.WriteLine($"Leaving: {history.Pop()}");

            Console.WriteLine($"Current Page after back: {history.Peek()}");

            history.Clear(); // فضينا الـ Stack
            bool canPop = history.TryPop(out string url);
            Console.WriteLine($"Can pop from empty? {canPop}");
            #endregion


        }
    }
}