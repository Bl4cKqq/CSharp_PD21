using System;
using System.Collections.Generic;

namespace Lab4_Library
{
    public class Library
    {
        private readonly List<Book> _books = new List<Book>();
        private readonly List<User> _users = new List<User>();

        public bool AddBook(Book book)
        {
            if (FindBookById(book.Id) != null)
            {
                Console.WriteLine($"[Помилка] Книга з ID={book.Id} вже існує в бібліотеці.");
                return false;
            }

            _books.Add(book);
            Console.WriteLine($"[+] Додано книгу: «{book.Title}» ({book.Author}), ID={book.Id}.");
            return true;
        }

        public bool AddUser(User user)
        {
            if (FindUserById(user.Id) != null)
            {
                Console.WriteLine($"[Помилка] Користувач з ID={user.Id} вже зареєстрований.");
                return false;
            }

            _users.Add(user);
            Console.WriteLine($"[+] Зареєстровано користувача: {user.Name}, ID={user.Id}.");
            return true;
        }

        public bool IsBookAvailable(int bookId)
        {
            Book? book = FindBookById(bookId);
            return book != null && book.IsAvailable;
        }

        public bool LendBook(int bookId, int userId)
        {
            Book? book = FindBookById(bookId);
            if (book == null)
            {
                Console.WriteLine($"[Помилка видачі] Книгу з ID={bookId} не знайдено в бібліотеці.");
                return false;
            }

            User? user = FindUserById(userId);
            if (user == null)
            {
                Console.WriteLine($"[Помилка видачі] Користувача з ID={userId} не знайдено.");
                return false;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine($"[Відмова] Книга «{book.Title}» (ID={book.Id}) вже орендована користувачем {book.RentedBy?.Name}.");
                return false;
            }

            book.MarkAsRented(user);
            user.AddRentedBook(book);
            Console.WriteLine($"[Успіх] Книгу «{book.Title}» (ID={book.Id}) видано користувачу {user.Name} (ID={user.Id}).");
            return true;
        }

        public bool ReturnBook(int bookId, int userId)
        {
            Book? book = FindBookById(bookId);
            if (book == null)
            {
                Console.WriteLine($"[Помилка повернення] Книгу з ID={bookId} не знайдено в бібліотеці.");
                return false;
            }

            User? user = FindUserById(userId);
            if (user == null)
            {
                Console.WriteLine($"[Помилка повернення] Користувача з ID={userId} не знайдено.");
                return false;
            }

            if (book.IsAvailable || !user.HasRentedBook(bookId) || book.RentedBy != user)
            {
                Console.WriteLine($"[Відмова] Користувач {user.Name} не орендував книгу «{book.Title}» (ID={book.Id}), тому не може її повернути.");
                return false;
            }

            user.RemoveRentedBook(book);
            book.MarkAsReturned();
            Console.WriteLine($"[Успіх] Користувач {user.Name} повернув книгу «{book.Title}» (ID={book.Id}). Книга знову доступна.");
            return true;
        }

        public void PrintAllBooks()
        {
            Console.WriteLine("\n--- ВСІ КНИГИ БІБЛІОТЕКИ ---");
            if (_books.Count == 0)
            {
                Console.WriteLine("  (книги відсутні)");
                return;
            }

            foreach (Book book in _books)
            {
                Console.WriteLine($"  {book}");
            }
        }

        public void PrintAvailableBooks()
        {
            Console.WriteLine("\n--- ДОСТУПНІ КНИГИ ---");
            bool found = false;
            foreach (Book book in _books)
            {
                if (book.IsAvailable)
                {
                    Console.WriteLine($"  {book}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("  (немає доступних книг)");
            }
        }

        public void PrintRentedBooks()
        {
            Console.WriteLine("\n--- КНИГИ В ОРЕНДІ ---");
            bool found = false;
            foreach (Book book in _books)
            {
                if (!book.IsAvailable)
                {
                    Console.WriteLine($"  {book}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("  (немає книг в оренді)");
            }
        }

        public void PrintUsers()
        {
            Console.WriteLine("\n--- КОРИСТУВАЧІ БІБЛІОТЕКИ ---");
            if (_users.Count == 0)
            {
                Console.WriteLine("  (користувачі відсутні)");
                return;
            }

            foreach (User user in _users)
            {
                Console.WriteLine($"  {user}");
                if (user.RentedBooks.Count == 0)
                {
                    Console.WriteLine("     -> Орендованих книг немає.");
                }
                else
                {
                    foreach (Book book in user.RentedBooks)
                    {
                        Console.WriteLine($"     -> [#{book.Id}] «{book.Title}» ({book.Author})");
                    }
                }
            }
        }

        private Book? FindBookById(int bookId)
        {
            foreach (Book book in _books)
            {
                if (book.Id == bookId)
                {
                    return book;
                }
            }
            return null;
        }

        private User? FindUserById(int userId)
        {
            foreach (User user in _users)
            {
                if (user.Id == userId)
                {
                    return user;
                }
            }
            return null;
        }
    }
}
