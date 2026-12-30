namespace Assignment12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1 - Student Grade Manager

            Console.WriteLine("--- Exercise 1: Student Grade Manager ---");

            // List allows access by index, sorting and adding/removing items.
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine("Count: " + grades.Count);
            Console.WriteLine("First grade: " + grades[0]);
            Console.WriteLine("Last grade: " + grades[grades.Count - 1]);

            grades.Sort();
            Console.WriteLine("Sorted grades: " + string.Join(", ", grades));

            // Find returns the first item that matches the predicate.
            int firstAbove90 = grades.Find(grade => grade > 90);
            Console.WriteLine("First grade above 90: " + firstAbove90);

            List<int> failingGrades = grades.FindAll(grade => grade < 75);
            Console.WriteLine("Failing grades: " + string.Join(", ", failingGrades));

            grades.RemoveAll(grade => grade < 75);
            Console.WriteLine("After removing failing grades: " + string.Join(", ", grades));

            Console.WriteLine("Contains 100: " + grades.Contains(100));

            List<string> gradeLabels = new List<string>();

            foreach (int grade in grades)
            {
                gradeLabels.Add($"Grade: {grade}");
            }

            Console.WriteLine("Grade labels:");

            foreach (string label in gradeLabels)
            {
                Console.WriteLine(label);
            }

            #endregion

            #region Exercise 2 - Leaderboard

            Console.WriteLine("\n--- Exercise 2: Leaderboard ---");

            // SortedList automatically keeps its keys sorted in ascending order.
            SortedList<int, string> leaderboard = new SortedList<int, string>();

            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            Console.WriteLine("Leaderboard:");

            foreach (KeyValuePair<int, string> player in leaderboard)
            {
                Console.WriteLine($"{player.Key} = {player.Value}");
            }

            Console.WriteLine("First key: " + leaderboard.Keys[0]);
            Console.WriteLine("First value: " + leaderboard.Values[0]);

            Console.WriteLine("Score 500 exists: " + leaderboard.ContainsKey(500));

            if (leaderboard.TryGetValue(999, out string? playerName))
            {
                Console.WriteLine("Player with score 999: " + playerName);
            }
            else
            {
                Console.WriteLine("Player with score 999: Not Found");
            }

            leaderboard.Remove(200);

            Console.WriteLine("Leaderboard after removing score 200:");

            foreach (KeyValuePair<int, string> player in leaderboard)
            {
                Console.WriteLine($"{player.Key} = {player.Value}");
            }

            #endregion

            #region Exercise 3 - Phone Book

            Console.WriteLine("\n--- Exercise 3: Phone Book ---");

            // Dictionary stores each contact name as a unique key.
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "555-0101" },
                { "Sara", "555-0102" },
                { "Ali", "555-0103" },
                { "Mona", "555-0104" }
            };

            phoneBook["Omar"] = "555-0105";
            Console.WriteLine("New contact: Omar - " + phoneBook["Omar"]);

            try
            {
                phoneBook.Add("Ahmed", "555-0106");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            bool added = phoneBook.TryAdd("Ahmed", "555-0106");
            Console.WriteLine("TryAdd duplicate succeeded: " + added);

            if (phoneBook.TryGetValue("Khaled", out string? phoneNumber))
            {
                Console.WriteLine("Khaled: " + phoneNumber);
            }
            else
            {
                Console.WriteLine("Khaled does not exist.");
            }

            string contact = phoneBook.GetValueOrDefault("Khaled", "Not Found");
            Console.WriteLine("Contact with fallback: " + contact);

            Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));

            #endregion

            #region Exercise 4 - Unique Email Validator

            Console.WriteLine("\n--- Exercise 4: Unique Email Validator ---");

            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // HashSet rejects duplicates, and OrdinalIgnoreCase ignores case.
            Console.WriteLine("Unique emails count: " + emails.Count);
            Console.WriteLine("Only two emails are stored because letter case is ignored.");
            Console.WriteLine("Emails: " + string.Join(", ", emails));

            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // Use separate copies because the set operations change the original set.
            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine("Union: " + string.Join(", ", union));

            HashSet<int> intersection = new HashSet<int>(setA);
            intersection.IntersectWith(setB);
            Console.WriteLine("Intersection: " + string.Join(", ", intersection));

            HashSet<int> difference = new HashSet<int>(setA);
            difference.ExceptWith(setB);
            Console.WriteLine("Difference (A - B): " + string.Join(", ", difference));

            HashSet<int> subset = new HashSet<int> { 1, 2 };
            Console.WriteLine("{1, 2} is a subset of A: " + subset.IsSubsetOf(setA));

            #endregion

            #region Exercise 5 - Print Queue Simulator

            Console.WriteLine("\n--- Exercise 5: Print Queue Simulator ---");

            // Queue follows FIFO: First-In, First-Out.
            Queue<string> documents = new Queue<string>();

            documents.Enqueue("Report.pdf");
            documents.Enqueue("Invoice.pdf");
            documents.Enqueue("Letter.docx");
            documents.Enqueue("Resume.pdf");
            documents.Enqueue("Photo.jpg");

            Console.WriteLine("Queue: " + string.Join(", ", documents));
            Console.WriteLine("Count: " + documents.Count);
            Console.WriteLine("Next document: " + documents.Peek());

            while (documents.Count > 0)
            {
                string document = documents.Dequeue();
                Console.WriteLine("Printing: " + document);
            }

            // TryDequeue returns false on an empty queue instead of throwing.
            bool dequeued = documents.TryDequeue(out string? nextDocument);
            Console.WriteLine("TryDequeue on empty queue: " + dequeued);

            #endregion

            #region Exercise 6 - Browser History

            Console.WriteLine("\n--- Exercise 6: Browser History ---");

            // Stack follows LIFO: Last-In, First-Out.
            Stack<string> history = new Stack<string>();

            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine("Current page: " + history.Peek());

            for (int i = 0; i < 3; i++)
            {
                string page = history.Pop();
                Console.WriteLine("Leaving: " + page);
            }

            Console.WriteLine("Current page after going back: " + history.Peek());

            // Empty the remaining history to test TryPop on an empty stack.
            history.Clear();

            // TryPop returns false on an empty stack instead of throwing.
            bool popped = history.TryPop(out string? lastPage);
            Console.WriteLine("TryPop on empty stack: " + popped);

            #endregion
        }
    }
}
