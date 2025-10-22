using Microsoft.AspNetCore.Mvc;
using TaskLabThree.Models;
using TaskLabThree.Models.Dtos;
using TaskLabThree.Storage;

namespace TaskLabThree.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _books;
    private readonly IAuthorRepository _authors;

    public BooksController(IBookRepository books, IAuthorRepository authors)
    {
        _books = books;
        _authors = authors;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetAll() => Ok(_books.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<Book> GetById(int id)
    {
        var book = _books.GetById(id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public ActionResult<Book> Create([FromBody] CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            ModelState.AddModelError(nameof(dto.Title), "Title is required");

        if (_authors.GetById(dto.AuthorId) is null)
            ModelState.AddModelError(nameof(dto.AuthorId), "Author does not exist");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var entity = new Book
        {
            Title = dto.Title.Trim(),
            PublishedYear = dto.PublishedYear,
            AuthorId = dto.AuthorId
        };

        var created = _books.Add(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateBookDto dto)
    {
        var existing = _books.GetById(id);
        if (existing is null) return NotFound();


        if (string.IsNullOrWhiteSpace(dto.Title))
            ModelState.AddModelError(nameof(dto.Title), "Title is required");
        if (_authors.GetById(dto.AuthorId) is null)
            ModelState.AddModelError(nameof(dto.AuthorId), "Author does not exist");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        existing.Title = dto.Title.Trim();
        existing.PublishedYear = dto.PublishedYear;
        existing.AuthorId = dto.AuthorId;

        return _books.Update(existing) ? NoContent() : Problem("Update failed");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _books.Delete(id) ? NoContent() : NotFound();
    }
}