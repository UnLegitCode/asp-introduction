using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Dto;

public record UserLoginDto(
    [Required]
    string Username,
    [Required]
    string Password,
    string? ErrorMessage,
    string? ReturnUrl
);