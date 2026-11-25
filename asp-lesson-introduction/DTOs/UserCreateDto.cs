namespace asp_lesson_introduction.DTOs;

// DTO, которое присылает пользователь для создания сущности
public record UserCreateDto(string Name, int Age);