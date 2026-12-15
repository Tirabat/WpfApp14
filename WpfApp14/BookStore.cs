using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WpfApp14
{
    public static class BookStore
    {
        private static readonly object Sync = new();
        private static readonly List<Book> Books = new();
        private static int _nextId = 1;

        private static readonly FileStorage Storage = new(
            Path.Combine(AppContext.BaseDirectory, "books.json"));

        static BookStore()
        {
            if (Storage.Exists())
            {
                foreach (var book in Storage.Load())
                {
                    Books.Add(Clone(book));
                    if (book.Id >= _nextId)
                        _nextId = book.Id + 1;
                }
            }
            else
            {
                AddInternal(new Book { Title = "Война и мир", Author = "Толстой", Price = 500 });
                AddInternal(new Book { Title = "Ромео и Джульетта", Author = "Шекспир", Price = 300 });
                AddInternal(new Book { Title = "Отцы и дети", Author = "Тургенев", Price = 400 });
                AddInternal(new Book { Title = "Мастер и Маргарита", Author = "Булгаков", Price = 600 });
                AddInternal(new Book { Title = "Собачье сердце", Author = "Булгаков", Price = 350 });
                AddInternal(new Book { Title = "Гамлет", Author = "Шекспир", Price = 450 });
                Persist();
            }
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
                AddInternal(book);
                Persist();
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

                Persist();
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
                Persist();
                return true;
            }
        }

        private static void AddInternal(Book book)
        {
            book.Id = _nextId++;
            Books.Add(Clone(book));
        }

        private static void Persist()
        {
            Storage.Save(Books.Select(Clone).ToList());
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