

namespace AlarmRemider;

public class AlarmReminderMethods
{
    public void Reminder(string message,DateTime time)
    {
        Console.WriteLine($"Alarm: {message} at {time:HH:mm:ss}");
    }
    
}