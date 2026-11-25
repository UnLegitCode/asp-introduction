namespace asp_lesson_introduction.Models;

// модель данных - пользователь (он же юзер)
public class User
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}