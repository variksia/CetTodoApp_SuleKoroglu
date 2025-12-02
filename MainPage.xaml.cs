using CetTodoApp.Data;
using System.Globalization;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
    private TodoRepository _repository;

    public MainPage()
    {
        InitializeComponent();

        _repository = new TodoRepository();

        MainThread.BeginInvokeOnMainThread(async () => await RefreshListView());
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Title.Text))
        {
            await DisplayAlert("Error", "Enter a task title", "OK");
            return;
        }

        if (DueDate.Date < DateTime.Today)
        {
            await DisplayAlert("Error", "You cannot create a task for a past date", "OK");
            return;
        }

        var newItem = new TodoItem
        {
            Title = Title.Text,
            DueDate = DueDate.Date,
            IsComplete = false
        };

        await _repository.SaveTodoAsync(newItem);

        Title.Text = string.Empty;
        DueDate.Date = DateTime.Now;

        await RefreshListView();
    }

    private async Task RefreshListView()
    {
        var allItems = await _repository.GetTodosAsync();
        TasksListView.ItemsSource = null;
        TasksListView.ItemsSource = allItems.Where(x => !x.IsComplete ||
                                                           (x.IsComplete && x.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
    }

    private async void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not TodoItem item) return;

        item.IsComplete = !item.IsComplete;
        await _repository.SaveTodoAsync(item);
        await RefreshListView();

        TasksListView.SelectedItem = null;
    }
}


public class StatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TodoItem item)
        {
            if (item.IsComplete)
                return Colors.Gray;

            if (item.DueDate.Date < DateTime.Today)
                return Colors.Red;
        }

        return Colors.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}