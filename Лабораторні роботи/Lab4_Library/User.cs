using System;
using System.Collections.Generic;

namespace Lab4_Library
{
    public class User
    {
        private readonly List<Book> _rentedBooks = new List<Book>();

        public int Id { get; }
        public string Name { get; }
        public IReadOnlyList<Book> RentedBooks => _rentedBooks.AsReadOnly();

        public User(int id, string name)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Ідентифікатор користувача має бути додатним числом.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Ім'я користувача не може бути порожнім.", nameof(name));
            }

            Id = id;
            Name = name.Trim();
        }

        internal void AddRentedBook(Book book)
        {
            if (!_rentedBooks.Contains(book))
            {
                _rentedBooks.Add(book);
            }
        }

        internal bool RemoveRentedBook(Book book)
        {
            return _rentedBooks.Remove(book);
        }

        public bool HasRentedBook(int bookId)
        {
            foreach (Book book in _rentedBooks)
            {
                if (book.Id == bookId)
                {
                    return true;
                }
            }
            return false;
        }

        public override string ToString()
        {
            return $"Користувач [#{Id}] {Name} (орендовано книг: {_rentedBooks.Count})";
        }
    }
}
