using System;
using System.Collections.Generic;
using System.Formats.Tar;


namespace JournalApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Journal myJournal = new Journal();
            Console.WriteLine("Welcome to the Journal Application!");
            Random random = new Random();

            List<string> prompts = new List<string>()
            {
               "Who was the most interesting person I interacted with today?",
                "What was the best part of my day?",
                "How did I see the hand of the Lord in my life today?",
                "What was the strongest emotion I felt today?",
                "If I had one thing I could do over today, what would it be?"
            };

            string choice = "";
            while (choice != "5")
            {
                Console.WriteLine("\nJournal Menu:");
                Console.WriteLine("1. Write a new journal entry");
                Console.WriteLine("2. Display all journal entries");
                Console.WriteLine("3. Load journal entries from a file");
                Console.WriteLine("4. Save journal entries to a file");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option (1-5): ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        string prompt = prompts[random.Next(prompts.Count)];
                        Console.WriteLine($"\nPrompt: {prompt}");
                        Console.Write("Your response: ");
                        string response = Console.ReadLine();
                        string date = DateTime.Now.ToString("yyyy-MM-dd");
                        Entry newEntry = new Entry(date, prompt, response);
                        myJournal.AddEntry(newEntry);
                        break;

                      case "2":
                        myJournal.DisplayEntries();
                        break;

                    case "3":

                        Console.WriteLine("\nEnter filename to save (e.g., journal.txt): ");
                        string saveFilename = Console.ReadLine();
                        myJournal.SaveToFile(saveFilename);

                        break;

                    case "4":
                        // Here you would add code to save journal entries to a file
                        Console.WriteLine("\nEnter filename to load (e.g., journal.txt): ");
                        string loadFilename = Console.ReadLine();
                        myJournal.LoadFromFile(loadFilename);
                        break;

                    case "5":
                        Console.WriteLine("Exiting the journal application. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please select a valid option.");
                        break;









                }


            }
        }

    }       
 }


 