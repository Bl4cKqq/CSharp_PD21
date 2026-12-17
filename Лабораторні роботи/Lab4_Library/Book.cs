using System;

namespace Lab4_Library
{
    public class Book
    {
        public int Id { get; }
        public string Title { get; }
        public string Author { get; }
        public bool IsAvailable { get; private set; }
        public User? RentedBy { get; private set; }

        public Book(int id, string title, string author)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Ідентифікатор книги має бути додатним числом.");
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Назва книги не може бути порожньою.", nameof(title));
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Автор книги не може бути порожнім.", nameof(author));
            }

            Id = id;
            Title = title.Trim();
            Author = author.Trim();
            IsAvailable = true;
            RentedBy = null;
        }

        internal void MarkAsRented(User user)
        {
            IsAvailable = false;
            RentedBy = user;
        }

        internal void MarkAsReturned()
        {
            IsAvailable = true;
            RentedBy = null;
        }

        public override string ToString()
        {
            string status = IsAvailable
                ? "Доступна"
                : $"В оренді (читач: {RentedBy?.Name}, ID={RentedBy?.Id})";
            return $"[#{Id}] «{Title}» — {Author} | Статус: {status}";
        }
    }
}
