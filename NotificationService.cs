namespace LekPrzypominajka;

public static partial class NotificationService
{
    public static Task ScheduleAsync(ReminderItem reminder)
    {
        if (reminder.When > DateTime.Now)
        {
            PlatformSchedule(reminder.Id, reminder.Emoji, reminder.Title, reminder.When);
        }

        return Task.CompletedTask;
    }

    public static Task CancelAsync(int id)
    {
        PlatformCancel(id);
        return Task.CompletedTask;
    }

    static partial void PlatformSchedule(int id, string emoji, string title, DateTime when);
    static partial void PlatformCancel(int id);
}
