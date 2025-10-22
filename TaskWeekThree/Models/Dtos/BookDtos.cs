using System.ComponentModel.DataAnnotations;

namespace TaskLabThree.Models.Dtos;

public record CreateBookDto(
[Required, StringLength(200)] string Title,
int? PublishedYear,
[Range(1, int.MaxValue)] int AuthorId
);


public record UpdateBookDto(
[Required, StringLength(200)] string Title,
int? PublishedYear,
[Range(1, int.MaxValue)] int AuthorId
);