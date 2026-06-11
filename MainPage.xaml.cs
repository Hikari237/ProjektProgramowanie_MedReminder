
using System.Globalization;

namespace LekPrzypominajka;

public partial class MainPage : ContentPage
{
    private readonly ReminderStore reminderStore = new();
    private DateTime visibleMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime selectedDate = DateTime.Today;

    public MainPage()
    {
        InitializeComponent();
        BuildWeekHeader();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BuildCalendar();
        LoadSelectedDay();
    }

    private void BuildWeekHeader()
    {
        string[] days = ["Pn", "Wt", "Śr", "Cz", "Pt", "So", "Nd"];

        for (int i = 0; i < days.Length; i++)
        {
            WeekHeaderGrid.Add(new Label
            {
                Text = days[i],
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#697371"),
                HorizontalTextAlignment = TextAlignment.Center
            }, i, 0);
        }
    }

    private void BuildCalendar()
    {
        CalendarGrid.Children.Clear();
        MonthLabel.Text = visibleMonth.ToString("MMMM yyyy", new CultureInfo("pl-PL"));

        int startOffset = ((int)visibleMonth.DayOfWeek + 6) % 7;
        int daysInMonth = DateTime.DaysInMonth(visibleMonth.Year, visibleMonth.Month);
        var reminders = reminderStore.GetAll();

        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(visibleMonth.Year, visibleMonth.Month, day);
            int cell = startOffset + day - 1;
            int row = cell / 7;
            int column = cell % 7;
            bool isSelected = date.Date == selectedDate.Date;
            bool hasReminder = reminders.Any(r => r.When.Date == date.Date);

            var button = new Button
            {
                Text = day.ToString(),
                FontSize = 14,
                CornerRadius = 8,
                Padding = 0,
                BackgroundColor = GetDayColor(isSelected, hasReminder),
                TextColor = isSelected ? Colors.White : Color.FromArgb("#26312F"),
                CommandParameter = date
            };
            button.Clicked += OnDayClicked;
            CalendarGrid.Add(button, column, row);
        }
    }

    private void LoadSelectedDay()
    {
        SelectedDateLabel.Text = selectedDate.ToString("dddd, d MMMM yyyy", new CultureInfo("pl-PL"));
        ReminderList.ItemsSource = reminderStore
            .GetForDate(selectedDate)
            .OrderBy(r => r.When)
            .ToList();
    }

    private void OnDayClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is DateTime date)
        {
            selectedDate = date;
            BuildCalendar();
            LoadSelectedDay();
        }
    }

    private void OnPreviousMonthClicked(object? sender, EventArgs e)
    {
        visibleMonth = visibleMonth.AddMonths(-1);
        selectedDate = visibleMonth;
        BuildCalendar();
        LoadSelectedDay();
    }

    private void OnNextMonthClicked(object? sender, EventArgs e)
    {
        visibleMonth = visibleMonth.AddMonths(1);
        selectedDate = visibleMonth;
        BuildCalendar();
        LoadSelectedDay();
    }

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddReminderPage(selectedDate));
    }

    private async void OnEditReminderClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is ReminderItem reminder)
        {
            await Navigation.PushAsync(new AddReminderPage(reminder));
        }
    }

    private async void OnDeleteReminderClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not ReminderItem reminder)
        {
            return;
        }

        bool confirm = await DisplayAlert("Usunąć?", "To przypomnienie zniknie z kalendarza.", "Usuń", "Anuluj");
        if (!confirm)
        {
            return;
        }

        reminderStore.Delete(reminder.Id);
        await NotificationService.CancelAsync(reminder.Id);
        BuildCalendar();
        LoadSelectedDay();
    }

    private static Color GetDayColor(bool isSelected, bool hasReminder)
    {
        if (isSelected)
        {
            return Color.FromArgb("#2E7D6B");
        }

        return hasReminder
            ? Color.FromArgb("#CFE8DD")
            : Color.FromArgb("#FFFFFF");
    }
}




