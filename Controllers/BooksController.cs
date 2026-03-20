using BookStoreApi.DTOs;
using BookStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<BookResponse>> GetAll()
    {
        var books = _bookService.GetAll();
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public ActionResult<BookResponse> GetById(int id)
    {
        try
        {
            var book = _bookService.GetById(id);

            if (book is null)
            {
                return NotFound(new { message = $"Book with id {id} was not found." });
            }

            return Ok(book);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult<BookResponse> Create([FromBody] CreateBookRequest request)
    {
        try
        {
            var createdBook = _bookService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public ActionResult<BookResponse> Update(int id, [FromBody] UpdateBookRequest request)
    {
        try
        {
            var updatedBook = _bookService.Update(id, request);

            if (updatedBook is null)
            {
                return NotFound(new { message = $"Book with id {id} was not found." });
            }

            return Ok(updatedBook);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
