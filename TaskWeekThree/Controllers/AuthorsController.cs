using Microsoft.AspNetCore.Mvc;
using TaskLabThree.Models;
using TaskLabThree.Models.Dtos;
using TaskLabThree.Storage;

namespace TaskLabThree.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorRepository _authors;
    private readonly IBookRepository _books;

    public AuthorsController(IAuthorRepository authors, IBookRepository books)
    {
        _authors = authors;
        _books = books;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Author>> GetAll() => Ok(_authors.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<Author> GetById(int id)
    {
        var author = _authors.GetById(id);
        return author is null ? NotFound() : Ok(author);
    }

    [HttpGet("{id:int}/books")]
    public ActionResult<IEnumerable<Book>> GetBooksByAuthor(int id)
    {
        var author = _authors.GetById(id);
        if (author is null) return NotFound();
        return Ok(_books.GetByAuthorId(id));
    }

    [HttpPost]
    public ActionResult<Author> Create([FromBody] CreateAuthorDto dto)
    {
        var entity = new Author { Name = dto.Name, DateOfBirth = dto.DateOfBirth };
        var created = _authors.Add(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateAuthorDto dto)
    {
        var existing = _authors.GetById(id);
        if (existing is null) return NotFound();
        existing.Name = dto.Name;
        existing.DateOfBirth = dto.DateOfBirth;
        return _authors.Update(existing) ? NoContent() : Problem("Update failed");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _authors.Delete(id) ? NoContent() : NotFound();
    }
}