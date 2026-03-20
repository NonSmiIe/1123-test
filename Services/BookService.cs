using BookStoreApi.DTOs;
using BookStoreApi.Models;
using BookStoreApi.Repositories.Interfaces;
using BookStoreApi.Services.Interfaces;

namespace BookStoreApi.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public IEnumerable<BookResponse> GetAll()
    {
        return _bookRepository.GetAll().Select(MapToResponse).ToList();
    }

    public BookResponse? GetById(int id)
    {
        ValidateId(id);

        var book = _bookRepository.GetById(id);
        return book is null ? null : MapToResponse(book);
    }

    public BookResponse Create(CreateBookRequest request)
    {
        ValidateBookRequest(request.Title, request.Author, request.YearPublished, request.IsAvailable);

        var bookToCreate = new Book
        {
            Title = request.Title!.Trim(),
            Author = request.Author!.Trim(),
            YearPublished = request.YearPublished!.Value,
            IsAvailable = request.IsAvailable!.Value
        };

        var createdBook = _bookRepository.Create(bookToCreate);
        return MapToResponse(createdBook);
    }

    public BookResponse? Update(int id, UpdateBookRequest request)
    {
        ValidateId(id);
        ValidateBookRequest(request.Title, request.Author, request.YearPublished, request.IsAvailable);

        var existingBook = _bookRepository.GetById(id);
        if (existingBook is null)
        {
            return null;
        }

        existingBook.Title = request.Title!.Trim();
        existingBook.Author = request.Author!.Trim();
        existingBook.YearPublished = request.YearPublished!.Value;
        existingBook.IsAvailable = request.IsAvailable!.Value;

        var updatedBook = _bookRepository.Update(existingBook);
        return updatedBook is null ? null : MapToResponse(updatedBook);
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Id must be greater than 0.");
        }
    }

    private static void ValidateBookRequest(
        string? title,
        string? author,
        int? yearPublished,
        bool? isAvailable)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Author is required.");
        }

        if (!yearPublished.HasValue)
        {
            throw new ArgumentException("YearPublished is required.");
        }

        if (yearPublished.Value <= 0)
        {
            throw new ArgumentException("YearPublished must be greater than 0.");
        }

        var currentYear = DateTime.UtcNow.Year;
        if (yearPublished.Value > currentYear)
        {
            throw new ArgumentException($"YearPublished must not be greater than the current year ({currentYear}).");
        }

        if (!isAvailable.HasValue)
        {
            throw new ArgumentException("IsAvailable is required.");
        }
    }

    private static BookResponse MapToResponse(Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            YearPublished = book.YearPublished,
            IsAvailable = book.IsAvailable
        };
    }
}
