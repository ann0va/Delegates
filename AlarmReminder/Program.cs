using System;
using AlarmRemider;

public class Program
{
   
   public  static void Main(string[] args)
    {
        
       AlarmReminderMethods handler = new AlarmReminderMethods() ;

       AlarmReminder alarmReminder = handler.Reminder;
       
       alarmReminder.Invoke("Wake up!", DateTime.Now);
       
       Console.ReadLine();
           




    }
}
