using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Dto;

public record UserUpdateDto(
    [Required]
    string Username,
    [Required]
    string Password
);