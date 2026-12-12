using System.Collections.Generic;
using System.Linq;

namespace WpfApp14
{
    public static class BookStore
    {
        private static readonly object Sync = new();
        private static readonly List<Book> Books = new();
        private static int _nextId = 1;

        static BookStore()
        {
            Add(new Book { Title = "Война и мир", Author = "Толстой", Price = 500 });
            Add(new Book { Title = "Ромео и Джульетта", Author = "Шекспир", Price = 300 });
            Add(new Book { Title = "Отцы и дети", Author = "Тургенев", Price = 400 });
            Add(new Book { Title = "Мастер и Маргарита", Author = "Булгаков", Price = 600 });
            Add(new Book { Title = "Собачье сердце", Author = "Булгаков", Price = 350 });
            Add(new Book { Title = "Гамлет", Author = "Шекспир", Price = 450 });
        }

        public static IReadOnlyList<Book> GetAll()
        {
            lock (Sync) return Books.Select(Clone).ToList();
        }

        public static Book? GetById(int id)
        {
            lock (Sync)
            {
                var b = Books.FirstOrDefault(x => x.Id == id);
                return b is null ? null : Clone(b);
            }
        }

        public static void Add(Book book)
        {
            lock (Sync)
            {
                book.Id = _nextId++;
                Books.Add(Clone(book));
            }
        }

        public static bool Update(Book book)
        {
            lock (Sync)
            {
                var existing = Books.FirstOrDefault(b => b.Id == book.Id);
                if (existing is null) return false;

                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Price = book.Price;
                return true;
            }
        }

        public static bool Delete(int id)
        {
            lock (Sync)
            {
                var b = Books.FirstOrDefault(x => x.Id == id);
                if (b is null) return false;
                Books.Remove(b);
                return true;
            }
        }

        private static Book Clone(Book b) => new()
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Price = b.Price
        };
    }
}