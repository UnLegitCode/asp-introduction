using asp_lesson_introduction.Configurations.Sources;

namespace asp_lesson_introduction.Configurations;

public static class ConfigurationBuilderExtensions
{
    /**
     * Перегрузка функции-решерения для регистрации нашего собственного источника конфигурации с кастомным параметром
    */
    public static void AddMySource(this IConfigurationBuilder builder, string customParameter)
    {
        builder.AddMySource(source =>
        {
            source.CustomParameter = customParameter;
        });
    }
    
    /**
     * Функция-решерения для регистрации нашего собственного источника конфигурации
    */
    public static void AddMySource(this IConfigurationBuilder builder, Action<MyConfigurationSource> configureSource)
    {
        builder.Add(configureSource);
    }
}