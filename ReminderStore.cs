
using System.Text.Json;

namespace LekPrzypominajka;

public class ReminderStore
{
    private const string StorageKey = "reminders";

    public List<ReminderItem> GetAll()
    {
        string json = Preferences.Get(StorageKey, "[]");
        return JsonSerializer.Deserialize<List<ReminderItem>>(json) ?? [];
    }

    public List<ReminderItem> GetForDate(DateTime date)
    {
        return GetAll()
            .Where(reminder => reminder.When.Date == date.Date)
            .ToList();
    }

    public void Add(ReminderItem reminder)
    {
        var reminders = GetAll();
        reminder.Id = reminders.Count == 0 ? 1 : reminders.Max(item => item.Id) + 1;
        reminders.Add(reminder);
        Save(reminders);
    }

    public void Update(ReminderItem reminder)
    {
        var reminders = GetAll();
        int index = reminders.FindIndex(item => item.Id == reminder.Id);

        if (index >= 0)
        {
            reminders[index] = reminder;
            Save(reminders);
        }
    }

    public void Delete(int id)
    {
        var reminders = GetAll();
        reminders.RemoveAll(item => item.Id == id);
        Save(reminders);
    }

    private static void Save(List<ReminderItem> reminders)
    {
        string json = JsonSerializer.Serialize(reminders);
        Preferences.Set(StorageKey, json);
    }
}
