namespace asp_lesson_introduction.DTOs;

// DTO, которое присылает пользователь для обновления имени юзера
public record UserNameUpdateDto(Guid Id, string Name);