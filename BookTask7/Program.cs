using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookTask7
{
    class Program
    {
        //static void Main(string[] args)
        //{
        class BorrowRecord
        {
            public string BookTitle { get; set; }
            public string UserName { get; set; }
            public DateTime BorrowDate { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
        }

        class borrowrecord
        {
            static void Main(string[] args)
            {
                // Sample Data
                List<BorrowRecord> borrowRecords = new List<BorrowRecord>
            {
                new BorrowRecord
                {
                    BookTitle = "C# Programming",
                    UserName = "Alice",
                    BorrowDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 2),
                    DueDate = DateTime.Now.AddDays(-5),
                    ReturnDate = null
                },
                new BorrowRecord
                {
                    BookTitle = "Database Systems",
                    UserName = "Bob",
                    BorrowDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 5),
                    DueDate = DateTime.Now.AddDays(5),
                    ReturnDate = null
                },
                new BorrowRecord
                {
                    BookTitle = "C# Programming",
                    UserName = "John",
                    BorrowDate = DateTime.Now.AddDays(-20),
                    DueDate = DateTime.Now.AddDays(-2),
                    ReturnDate = null
                },
                new BorrowRecord
                {
                    BookTitle = "Networking",
                    UserName = "Alice",
                    BorrowDate = DateTime.Now.AddDays(-15),
                    DueDate = DateTime.Now.AddDays(-1),
                    ReturnDate = null
                },
                new BorrowRecord
                {
                    BookTitle = "Database Systems",
                    UserName = "Alice",
                    BorrowDate = DateTime.Now.AddDays(-10),
                    DueDate = DateTime.Now.AddDays(-3),
                    ReturnDate = DateTime.Now.AddDays(-1)
                },
                new BorrowRecord
                {
                    BookTitle = "Operating Systems",
                    UserName = "Bob",
                    BorrowDate = DateTime.Now.AddDays(-8),
                    DueDate = DateTime.Now.AddDays(-2),
                    ReturnDate = null
                }
            };

                // 1a. Total books borrowed in the current month
                int totalBorrowedThisMonth = borrowRecords.Count(r =>
                    r.BorrowDate.Month == DateTime.Now.Month &&
                    r.BorrowDate.Year == DateTime.Now.Year);

                Console.WriteLine("===== Library Statistics =====");
                Console.WriteLine("Total Books Borrowed This Month: {totalBorrowedThisMonth}");

                // 1b. Most Borrowed Books
                Console.WriteLine("\nMost Borrowed Books:");
                var mostBorrowedBooks = borrowRecords
                    .GroupBy(r => r.BookTitle)
                    .Select(g => new
                    {
                        Book = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count);

                foreach (var book in mostBorrowedBooks)
                {
                    Console.WriteLine("{book.Book} - {book.Count} times");
                }

                // 1c. Users with the Most Overdue Books
                Console.WriteLine("\nUsers with the Most Overdue Books:");

                var overdueUsers = borrowRecords
                    .Where(r => r.ReturnDate == null && r.DueDate < DateTime.Now)
                    .GroupBy(r => r.UserName)
                    .Select(g => new
                    {
                        User = g.Key,
                        OverdueCount = g.Count()
                    })
                    .OrderByDescending(x => x.OverdueCount);

                foreach (var user in overdueUsers)
                {
                    Console.WriteLine("{user.User} - {user.OverdueCount} overdue book(s)");
                }

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
}