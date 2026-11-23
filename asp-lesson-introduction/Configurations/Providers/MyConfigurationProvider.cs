using asp_lesson_introduction.Configurations.Sources;

namespace asp_lesson_introduction.Configurations.Providers;

public class MyConfigurationProvider(MyConfigurationSource source) : ConfigurationProvider
{
    /**
     * Загрузка конфигурации в словарь Data 
    */
    public override void Load()
    {
        Data["ApplicationName"] = "asp-lesson-introduction";
        Data["GroupName"] = "PV-524";
        Data["CustomProvider"] = source.CustomParameter;
    }
}