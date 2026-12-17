using System;
using System.Text;

namespace Lab4_Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Library library = new Library();

            Console.WriteLine("=== 1. ПОЧАТКОВЕ НАПОВНЕННЯ БІБЛІОТЕКИ ===");
            library.AddBook(new Book(1, "Кобзар", "Тарас Шевченко"));
            library.AddBook(new Book(2, "Тіні забутих предків", "Михайло Коцюбинський"));
            library.AddBook(new Book(3, "Чистий код", "Роберт Мартін"));
            library.AddBook(new Book(4, "CLR via C#", "Джеффрі Ріхтер"));

            library.AddUser(new User(101, "Денис Нєгой"));
            library.AddUser(new User(102, "Олена Коваленко"));

            Console.WriteLine("\n=== 2. ПЕРЕГЛЯД ПОЧАТКОВОГО СТАНУ ТА ДОСТУПНИХ КНИГ ===");
            library.PrintAllBooks();
            library.PrintAvailableBooks();
            library.PrintUsers();

            Console.WriteLine("\n=== 3. ВИДАЧА КНИГ КОРИСТУВАЧАМ ===");
            library.LendBook(bookId: 3, userId: 101);
            library.LendBook(bookId: 1, userId: 102);

            Console.WriteLine("\n=== 4. СПРОБА ПОВТОРНО ВИДАТИ ВЖЕ ОРЕНДОВАНУ КНИГУ ТА НЕІСНУЮЧУ КНИГУ ===");
            library.LendBook(bookId: 3, userId: 102);
            library.LendBook(bookId: 99, userId: 101);

            Console.WriteLine("\n=== 5. ПЕРЕГЛЯД ДОСТУПНИХ, ОРЕНДОВАНИХ КНИГ ТА КОРИСТУВАЧІВ ===");
            library.PrintAvailableBooks();
            library.PrintRentedBooks();
            library.PrintUsers();

            Console.WriteLine("\n=== 6. КОНТРОЛЬ ПОВЕРНЕННЯ (СПРОБА ПОВЕРНУТИ ЧУЖУ КНИГУ) ===");
            library.ReturnBook(bookId: 3, userId: 102);

            Console.WriteLine("\n=== 7. ПОВЕРНЕННЯ КНИГИ ТА ПОВТОРНА ПЕРЕВІРКА ДОСТУПНОСТІ ===");
            library.ReturnBook(bookId: 3, userId: 101);
            Console.WriteLine($"Перевірка доступності книги ID=3 («Чистий код»): {(library.IsBookAvailable(3) ? "Доступна для оренди" : "Недоступна")}");

            library.PrintAvailableBooks();
            library.PrintRentedBooks();
            library.PrintUsers();
        }
    }
}
