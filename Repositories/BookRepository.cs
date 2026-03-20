using BookStoreApi.Models;
using BookStoreApi.Repositories.Interfaces;

namespace BookStoreApi.Repositories;

public class BookRepository : IBookRepository
{
    private readonly List<Book> _books =
    [
        new Book
        {
            Id = 1,
            Title = "Clean Code",
            Author = "Robert C. Martin",
            YearPublished = 2008,
            IsAvailable = true
        },
        new Book
        {
            Id = 2,
            Title = "The Pragmatic Programmer",
            Author = "Andrew Hunt",
            YearPublished = 1999,
            IsAvailable = true
        },
        new Book
        {
            Id = 3,
            Title = "Domain-Driven Design",
            Author = "Eric Evans",
            YearPublished = 2003,
            IsAvailable = false
        }
    ];

    private readonly object _syncRoot = new();

    public IEnumerable<Book> GetAll()
    {
        lock (_syncRoot)
        {
            return _books.Select(Clone).ToList();
        }
    }

    public Book? GetById(int id)
    {
        lock (_syncRoot)
        {
            var book = _books.FirstOrDefault(item => item.Id == id);
            return book is null ? null : Clone(book);
        }
    }

    public Book Create(Book book)
    {
        lock (_syncRoot)
        {
            var nextId = _books.Count == 0 ? 1 : _books.Max(item => item.Id) + 1;

            var bookToStore = Clone(book);
            bookToStore.Id = nextId;
            _books.Add(bookToStore);

            return Clone(bookToStore);
        }
    }

    public Book? Update(Book book)
    {
        lock (_syncRoot)
        {
            var existingBook = _books.FirstOrDefault(item => item.Id == book.Id);
            if (existingBook is null)
            {
                return null;
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.YearPublished = book.YearPublished;
            existingBook.IsAvailable = book.IsAvailable;

            return Clone(existingBook);
        }
    }

    private static Book Clone(Book book)
    {
        return new Book
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            YearPublished = book.YearPublished,
            IsAvailable = book.IsAvailable
        };
    }
}
