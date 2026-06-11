namespace LekPrzypominajka;

public partial class AddReminderPage : ContentPage
{
    private readonly ReminderStore reminderStore = new();
    private readonly ReminderItem? editedReminder;

    public AddReminderPage(DateTime selectedDate)
    {
        InitializeComponent();
        StartDatePicker.Date = selectedDate.Date;
        EndDatePicker.Date = selectedDate.Date;
        TimePicker.Time = DateTime.Now.AddMinutes(5).TimeOfDay;
    }

    public AddReminderPage(ReminderItem reminder)
    {
        InitializeComponent();
        editedReminder = reminder;
        Title = "Edytuj przypomnienie";
        SaveButton.Text = "Zapisz zmiany";
        EmojiEntry.Text = reminder.Emoji;
        TitleEntry.Text = reminder.Title;
        StartDatePicker.Date = reminder.When.Date;
        EndDatePicker.Date = reminder.When.Date;
        EndDateLabel.IsVisible = false;
        EndDatePicker.IsVisible = false;
        TimePicker.Time = reminder.When.TimeOfDay;
    }

    private void OnEmojiClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            EmojiEntry.Text = button.Text;
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        string emoji = string.IsNullOrWhiteSpace(EmojiEntry.Text) ? "💊" : EmojiEntry.Text.Trim();
        string title = TitleEntry.Text?.Trim() ?? string.Empty;
        DateTime startDate = StartDatePicker.Date.Date;
        DateTime endDate = EndDatePicker.Date.Date;
        DateTime when = startDate + TimePicker.Time;

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageLabel.Text = "Wpisz krótką nazwę przypomnienia.";
            return;
        }

        if (endDate < startDate)
        {
            MessageLabel.Text = "Data zakończenia nie może być wcześniejsza.";
            return;
        }

        if (editedReminder is not null && when <= DateTime.Now)
        {
            MessageLabel.Text = "Wybierz przyszłą datę i godzinę.";
            return;
        }

        var reminder = new ReminderItem
        {
            Id = editedReminder?.Id ?? 0,
            Emoji = emoji,
            Title = title,
            When = when
        };

        if (editedReminder is null)
        {
            int createdCount = 0;

            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                DateTime reminderTime = date + TimePicker.Time;
                if (reminderTime <= DateTime.Now)
                {
                    continue;
                }

                var dailyReminder = new ReminderItem
                {
                    Emoji = emoji,
                    Title = title,
                    When = reminderTime
                };

                reminderStore.Add(dailyReminder);
                await NotificationService.ScheduleAsync(dailyReminder);
                createdCount++;
            }

            if (createdCount == 0)
            {
                MessageLabel.Text = "W wybranym zakresie nie ma przyszłych terminów.";
                return;
            }
        }
        else
        {
            await NotificationService.CancelAsync(reminder.Id);
            reminderStore.Update(reminder);
            await NotificationService.ScheduleAsync(reminder);
        }

        await DisplayAlert("Gotowe", "Przypomnienie zostało zapisane.", "OK");
        await Navigation.PopAsync();
    }
}
