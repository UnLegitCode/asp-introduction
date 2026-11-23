using asp_lesson_introduction.Configurations.Providers;

namespace asp_lesson_introduction.Configurations.Sources;

/**
 * Кастомный источник конфигурации
*/
public class MyConfigurationSource : IConfigurationSource
{
    public string CustomParameter { get; set; } = string.Empty;
    
    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new MyConfigurationProvider(this);
    }
}