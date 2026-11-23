namespace asp_lesson_introduction.Configurations;

public class MailSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 0;

    public override string ToString()
    {
        return $"Address: {Host}:{Port}";
    }
}