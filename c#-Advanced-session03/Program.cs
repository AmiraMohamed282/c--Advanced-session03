using System;
using System.Collections.Generic;
using System.Linq;

namespace c__Advanced_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise_01
           

            //Student Grade Manager (1)
            List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //Print the Collection (2)
            //foreach (var grade in grades)
            //{
            //    Console.WriteLine(grade);
            //}

            //Print Count , first , last
            //Console.WriteLine($"Count: {grades.Count}");
            //Console.WriteLine($"First: {grades.First()}");
            //Console.WriteLine($"Last: {grades.Last()}");

            //Sort(3)
            //grades.Sort();
            //Console.WriteLine("Sorted grades:");
            //foreach (var grade in grades)
            //{
            //    Console.WriteLine(grade);
            //}

            //(4)
            //int filterGrade = grades.Find(g => g > 90);
            //Console.WriteLine($"First grade above 90: {filterGrade}");

            //(5)
            //List<int> filterGrades = grades.FindAll(g => g < 75);
            //Console.WriteLine("Failing grades:");
            //foreach (var grade in filterGrades)
            //{
            //    Console.WriteLine(grade);
            //}

            //(6)
            //grades.RemoveAll(g => g < 75);
            //Console.WriteLine("After removing failing grades:");
            //foreach (var grade in grades)
            //{
            //    Console.WriteLine(grade);
            //}

            //(7)
            //Console.WriteLine($"Contains 100: {grades.Contains(100)}");

            //(8)
            //List<string> stringGrade = new List<string>();
            //foreach (var grade in grades)
            //{
            //    stringGrade.Add($"Grade: {grade}");
            //}
            //foreach (var item in stringGrade)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Exercise_02
            

            //Leaderboard (1)
            SortedDictionary<int, string> players = new()
            {
                [500] = "Ahmed",
                [200] = "Sara",
                [800] = "Ali",
                [350] = "Mona"
            };

            //(2)
            //foreach (var item in players)
            //{
            //    Console.WriteLine($"Player: {item.Key} , {item.Value}");
            //}

            //(3)
            //Console.WriteLine($"First Key: {players.First().Key}");
            //Console.WriteLine($"First Value: {players.First().Value}");

            //(4)
            //Console.WriteLine($"Score 500 exists: {players.ContainsKey(500)}");

            //(5)
            //if (players.TryGetValue(999, out string? playerName))
            //{
            //    Console.WriteLine($"Player: {playerName}");
            //}
            //else
            //{
            //    Console.WriteLine("No player with score 999");
            //}

            //(6)
            //players.Remove(200);
            //Console.WriteLine("Updated list:");
            //foreach (var player in players)
            //{
            //    Console.WriteLine($"Player: {player.Key} , {player.Value}");
            //}
            #endregion

            #region Exercise_03
            

            //Phone Book (1)
            Dictionary<string, string> phoneBook = new()
            {
                ["Ahmed"] = "01011111111",
                ["Sara"] = "01122222222",
                ["Ali"] = "01233333333",
                ["Mona"] = "01544444444"
            };

            //(2)
            //phoneBook["Omar"] = "01055555555";
            //Console.WriteLine($"Omar: {phoneBook["Omar"]}");

            //(3)
            //try
            //{
            //    phoneBook.Add("Ahmed", "01099999999");
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}

            //(4)
            //bool isAdded = phoneBook.TryAdd("Sara", "01188888888");
            //Console.WriteLine($"TryAdd succeeded: {isAdded}");

            //(5)
            //Console.WriteLine($"Youssef exists: {phoneBook.ContainsKey("Youssef")}");

            //(6)
            //string contact = phoneBook.GetValueOrDefault("Youssef", "Not Found");
            //Console.WriteLine(contact);

            //(7)
            //Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            //Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");
            #endregion

            #region Exercise_04
            

            //Unique Email Validator (1)
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //(2)
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            //(3)
            //Console.WriteLine($"Count: {emails.Count}");

            //(4)
            HashSet<int> setA = new() { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new() { 4, 5, 6, 7, 8 };

            //(5)
            
            //HashSet<int> unionSet = new(setA);
            //unionSet.UnionWith(setB);
            //Console.WriteLine($"Union: {string.Join(", ", unionSet)}");

            //HashSet<int> intersectSet = new(setA);
            //intersectSet.IntersectWith(setB);
            //Console.WriteLine($"Intersect: {string.Join(", ", intersectSet)}");

            //HashSet<int> exceptSet = new(setA);
            //exceptSet.ExceptWith(setB);
            //Console.WriteLine($"Except: {string.Join(", ", exceptSet)}");

            //(6)
            //HashSet<int> subSet = new() { 1, 2 };
            //Console.WriteLine($"Is {{1,2}} subset of A: {subSet.IsSubsetOf(setA)}");
            #endregion

            #region Exercise_05
            

            //Print Queue Simulator
            Queue<string> documents = new Queue<string>();
            documents.Enqueue("Report.pdf");
            documents.Enqueue("Invoice.pdf");
            documents.Enqueue("Letter.docx");
            documents.Enqueue("Resume.pdf");
            documents.Enqueue("Photo.jpg");

            //(1)
            //foreach (var document in documents)
            //{
            //    Console.WriteLine(document);
            //}
            //Console.WriteLine($"Count: {documents.Count}");

            //(2)
            //Console.WriteLine($"Next: {documents.Peek()}");

            //(3)
            //while (documents.Count > 0)
            //{
            //    Console.WriteLine($"Printing: {documents.Dequeue()}");
            //}

            //(4)
            //bool isDequeued = documents.TryDequeue(out string? nextDocument);
            //Console.WriteLine($"TryDequeue succeeded: {isDequeued}");
            #endregion

            #region Exercise_06

            //Browser History (1)
            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            //(2)
            //Console.WriteLine($"Current page: {history.Peek()}");

            //(3)
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Leaving: {history.Pop()}");
            //}

            //(4)
            //Console.WriteLine($"Current page: {history.Peek()}");

            //(5)
            
            //history.Clear();
            //bool isPopped = history.TryPop(out string? page);
            //Console.WriteLine($"TryPop succeeded: {isPopped}");
            #endregion
        }
    }
}