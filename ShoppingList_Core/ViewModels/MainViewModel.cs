using System.Collections.ObjectModel;
using ShoppingList_Core.Models;
using ShoppingList_Core.Services;

namespace ShoppingList_Core.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    private string _newTaskTitle = "";
    private Category _selectedCategory;

    public MainViewModel(IDatabaseService db)
    {
        _db = db;

        CategoryList = Categories.All;
        _selectedCategory = CategoryList[0];

        Tasks = new ObservableCollection<TaskItemViewModel>();
        AddTaskCommand = new RelayCommand(AddTask, () => !string.IsNullOrWhiteSpace(NewTaskTitle));

        LoadTasks();
    }

    public ObservableCollection<TaskItemViewModel> Tasks { get; }

    public IReadOnlyList<Category> CategoryList { get; }

    public RelayCommand AddTaskCommand { get; }

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            if (SetProperty(ref _newTaskTitle, value))
            {
                AddTaskCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public Category SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (value != null)
            {
                SetProperty(ref _selectedCategory, value);
            }
        }
    }

    private void LoadTasks()
    {
        Tasks.Clear();
        foreach (TaskItem task in _db.GetTasks())
        {
            Tasks.Add(CreateTaskViewModel(task));
        }
    }

    private TaskItemViewModel CreateTaskViewModel(TaskItem task)
    {
        return new TaskItemViewModel(task, _db, RemoveTask);
    }

    private void AddTask()
    {
        string title = NewTaskTitle.Trim();
        int categoryId = SelectedCategory.Id;

        int id = _db.AddTask(title, categoryId);
        TaskItem task = new TaskItem { Id = id, Title = title, CategoryId = categoryId };

        Tasks.Add(CreateTaskViewModel(task));
        NewTaskTitle = "";
    }

    private void RemoveTask(TaskItemViewModel task)
    {
        Tasks.Remove(task);
    }
}
