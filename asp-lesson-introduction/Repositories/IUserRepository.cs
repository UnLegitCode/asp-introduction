using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

// репозиторий для работы с хранилищем данных
public interface IUserRepository
{
    // получение полного списка юзеров
    List<User> FindAll();
    
    // получение конкретного юзера по ID
    User? FindById(Guid id);
    
    // сохранение (добавление/полное обновление) юзера
    User Save(User user);
    
    // удаление юзера по ID
    void DeleteById(Guid id);
    
    // проверка наличия юзера по ID
    bool ExistsById(Guid id);
}