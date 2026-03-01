using System.Collections.ObjectModel;

namespace ToDoListView;

public partial class MainPage : ContentPage
{
    private ObservableCollection<ToDoClass> todoItems;
    private int nextId = 1;
    private ToDoClass? selectedItem;

    public MainPage()
    {
        InitializeComponent();
        todoItems = new ObservableCollection<ToDoClass>();
        todoLV.ItemsSource = todoItems;
    }

    private async void AddToDoItem(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a title", "OK");
            return;
        }

        var newItem = new ToDoClass
        {
            id = nextId++,
            title = titleEntry.Text,
            detail = detailsEditor.Text ?? ""
        };

        todoItems.Add(newItem);
        ClearInputs();
    }

    private async void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedItem == null) return;

        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a title", "OK");
            return;
        }

        selectedItem.title = titleEntry.Text;
        selectedItem.detail = detailsEditor.Text ?? "";

        ClearInputs();
        ResetButtons();
        selectedItem = null;
    }

    private void DeleteToDoItem(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button == null) return;

        int itemId = int.Parse(button.ClassId);
        var itemToDelete = todoItems.FirstOrDefault(x => x.id == itemId);

        if (itemToDelete != null)
        {
            todoItems.Remove(itemToDelete);
        }
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null) return;

        selectedItem = e.SelectedItem as ToDoClass;
        if (selectedItem != null)
        {
            titleEntry.Text = selectedItem.title;
            detailsEditor.Text = selectedItem.detail;

            addBtn.IsVisible = false;
            editBtn.IsVisible = true;
            cancelBtn.IsVisible = true;
        }
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item == null) return;
        ((ListView)sender).SelectedItem = null;
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        ClearInputs();
        ResetButtons();
        selectedItem = null;
    }

    private void ClearInputs()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;
    }

    private void ResetButtons()
    {
        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }
}