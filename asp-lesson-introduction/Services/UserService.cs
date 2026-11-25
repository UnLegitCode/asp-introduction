using asp_lesson_introduction.DTOs;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;

namespace asp_lesson_introduction.Services;

// сервис с бизнес-логикой обработки юзеров
public class UserService(IUserRepository userRepository, UserMapper userMapper) {

    // получение полного списка DTO юзеров
    public List<UserDto> ListUsers() => userMapper.ModelToDto(userRepository.FindAll());

    // внутренний метод для получения модели данных юзера по ID, выбрасывающий ошибку, если юзер не найден
    private User _GetById(Guid id) => userRepository.FindById(id) ?? throw new UserNotFoundException(); 

    // получение DTO конкретного юзера по ID
    public UserDto GetById(Guid id) => userMapper.ModelToDto(_GetById(id));

    // создание нового юзера
    public UserDto CreateUser(UserCreateDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Age = dto.Age
        };
        
        return userMapper.ModelToDto(userRepository.Save(user));
    }

    // полное обновление существующего юзера
    public UserDto UpdateUser(UserDto dto)
    {
        if (!userRepository.ExistsById(dto.Id))
        {
            throw new UserNotFoundException();
        }

        var user = userRepository.Save(userMapper.DtoToModel(dto));
        
        return userMapper.ModelToDto(user);
    }
    
    // точечное обновления (только имя) существующего юзера
    public UserDto UpdateUserName(UserNameUpdateDto dto)
    {
        var user = _GetById(dto.Id);
        
        user.Name = dto.Name;
        
        return userMapper.ModelToDto(userRepository.Save(user));
    }
    
    // удаление существующего юзера по ID
    public void DeleteUser(Guid id) => userRepository.DeleteById(id);
}