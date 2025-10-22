using System.ComponentModel.DataAnnotations;

namespace TaskLabThree.Models.Dtos;

public record CreateAuthorDto(
[Required, StringLength(150)] string Name,
DateOnly? DateOfBirth
);

public record UpdateAuthorDto(
[Required, StringLength(150)] string Name,
DateOnly? DateOfBirth
);