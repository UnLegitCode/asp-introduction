using asp_lesson_introduction.Configurations;
using Microsoft.Extensions.Options;

namespace asp_lesson_introduction.Services;

public class TestService(IOptions<MailSettings> mailSettingsOptions)
{
    private readonly MailSettings _mailSettings = mailSettingsOptions.Value;
    
    public void Test()
    {
        Console.WriteLine(_mailSettings);
    }
}