using System;
using System.Linq;
using publicationsmanagement.Models;

namespace publicationsmanagement
{
    class Program
    {
        static void Main(string[] args)
        {
            using var ctx = new LibraryContext();

            while (true)
            {
                Console.WriteLine("\n=== Library Management System (Code First) ===");
                Console.WriteLine("1. List Publications");
                Console.WriteLine("2. Add Publication");
                Console.WriteLine("3. Register User");
                Console.WriteLine("4. Borrow Book");
                Console.WriteLine("5. Return Book");
                Console.WriteLine("6. List Borrowed Books");
                Console.WriteLine("7. Exit");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ListPublications(ctx);
                        break;
                    case "2":
                        AddPublication(ctx);
                        break;
                    case "3":
                        RegisterUser(ctx);
                        break;
                    case "4":
                        BorrowBook(ctx);
                        break;
                    case "5":
                        ReturnBook(ctx);
                        break;
                    case "6":
                        ListBorrowedBooks(ctx);
                        break;
                    case "7":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        // 1. List all publications
        static void ListPublications(LibraryContext ctx)
        {
            var pubs = ctx.Publications.ToList();
            Console.WriteLine("\n--- Publications ---");
            foreach (var p in pubs)
            {
                Console.WriteLine($"{p.IsbnNumber} - {p.Title} by {p.Author}");
            }
        }

        // 2. Add a new publication
        static void AddPublication(LibraryContext ctx)
        {
            Console.Write("Enter ISBN: ");
            string isbn = Console.ReadLine() ?? "";
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Author: ");
            string author = Console.ReadLine() ?? "";

            var pub = new Publication { IsbnNumber = isbn, Title = title, Author = author };
            ctx.Publications.Add(pub);
            ctx.SaveChanges();
            Console.WriteLine("Publication added successfully!");
        }

        // 3. Register a new user
        static void RegisterUser(LibraryContext ctx)
        {
            Console.Write("Enter Username: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";
            Console.Write("Enter Password: ");
            string password = Console.ReadLine()    ?? "";

            var user = new User { Username = username, Email = email, Password = password };
            ctx.Users.Add(user);
            ctx.SaveChanges();
            Console.WriteLine($"User registered successfully! UserID = {user.UserId}");
        }

        // 4. Borrow a book
        static void BorrowBook(LibraryContext ctx)
        {
            Console.Write("Enter UserID: ");
            int userId = int.Parse(Console.ReadLine()?? "");
            Console.Write("Enter ISBN of book to borrow: ");
            string isbn = Console.ReadLine() ?? "";

            var borrowing = new Borrowing
            {
                UserId = userId,
                IsbnNumber = isbn,
                BorrowedDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14)
            };

            ctx.Borrowings.Add(borrowing);
            ctx.SaveChanges();
            Console.WriteLine("Book borrowed successfully!");
        }

        // 5. Return a book
        static void ReturnBook(LibraryContext ctx)
        {
            Console.Write("Enter BorrowingID to return: ");
            int borrowingId = int.Parse(Console.ReadLine() ?? "");

            var borrowing = ctx.Borrowings.FirstOrDefault(b => b.BorrowingId == borrowingId);
            if (borrowing != null && borrowing.ReturnDate == null)
            {
                borrowing.ReturnDate = DateTime.Now;
                ctx.SaveChanges();
                Console.WriteLine("Book returned successfully!");
            }
            else
            {
                Console.WriteLine("Borrowing not found or already returned.");
            }
        }

        // 6. List borrowed books with user info
        static void ListBorrowedBooks(LibraryContext ctx)
        {
            var borrowed = ctx.Borrowings
                .Where(b => b.ReturnDate == null)
                .Select(b => new
                {
                    b.BorrowingId,
                    b.User.Username,
                    b.Publication.Title,
                    b.BorrowedDate,
                    b.DueDate
                })
                .ToList();

            Console.WriteLine("\n--- Borrowed Books ---");
            foreach (var b in borrowed)
            {
                Console.WriteLine($"BorrowingID: {b.BorrowingId}, User: {b.Username}, Book: {b.Title}, Borrowed: {b.BorrowedDate}, Due: {b.DueDate}");
            }
        }
    }
}
