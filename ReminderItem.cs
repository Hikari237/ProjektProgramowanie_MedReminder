namespace LekPrzypominajka;

public class ReminderItem
{
    public int Id { get; set; }
    public string Emoji { get; set; } = "💊";
    public string Title { get; set; } = string.Empty;
    public DateTime When { get; set; }

    public string TimeText => When.ToString("HH:mm");
    public string DisplayDate => When.ToString("dd.MM.yyyy");
}
