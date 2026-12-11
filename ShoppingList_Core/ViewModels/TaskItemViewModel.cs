using System.Collections.ObjectModel;
using System.Windows.Input;
using ShoppingList_Core.Models;
using ShoppingList_Core.Services;

namespace ShoppingList_Core.ViewModels;

public class TaskItemViewModel : ObservableObject
{
    private readonly TaskItem _task;
    private readonly IDatabaseService _db;
    private readonly Action<TaskItemViewModel> _onDeleted;
    private readonly RelayCommand _addSubtaskCommand;

    private string _newSubtaskTitle = "";
    private bool _isExpanded;

    public TaskItemViewModel(TaskItem task, IDatabaseService db, Action<TaskItemViewModel> onDeleted)
    {
        _task = task;
        _db = db;
        _onDeleted = onDeleted;

        Subtasks = new ObservableCollection<SubtaskViewModel>(
            task.Subtasks.Select(CreateSubtaskViewModel));

        DeleteCommand = new RelayCommand(Delete);
        ToggleSubtasksCommand = new RelayCommand(() => IsExpanded = !IsExpanded);
        _addSubtaskCommand = new RelayCommand(
            AddSubtask,
            () => !string.IsNullOrWhiteSpace(NewSubtaskTitle));
    }

    public ObservableCollection<SubtaskViewModel> Subtasks { get; }

    public ICommand DeleteCommand { get; }
    public ICommand ToggleSubtasksCommand { get; }
    public ICommand AddSubtaskCommand => _addSubtaskCommand;

    public int Id => _task.Id;

    public string Title => _task.Title;

    public bool IsDone
    {
        get => _task.IsDone;
        set
        {
            if (_task.IsDone == value)
            {
                return;
            }

            _task.IsDone = value;
            _db.UpdateTask(_task);
            OnPropertyChanged();
        }
    }

    public string Color => Categories.GetById(_task.CategoryId).Color;

    public string CategoryName => Categories.GetById(_task.CategoryId).Name;

    public string NewSubtaskTitle
    {
        get => _newSubtaskTitle;
        set
        {
            if (SetProperty(ref _newSubtaskTitle, value))
            {
                _addSubtaskCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (SetProperty(ref _isExpanded, value))
            {
                OnPropertyChanged(nameof(SubtasksButtonText));
            }
        }
    }

    /// <summary>Текст кнопки раскрытия подзадач, например «▸ 1/3».</summary>
    public string SubtasksButtonText
    {
        get
        {
            string arrow = IsExpanded ? "▾" : "▸";
            if (Subtasks.Count == 0)
            {
                return arrow + " подзадачи";
            }

            int done = Subtasks.Count(s => s.IsDone);
            return $"{arrow} {done}/{Subtasks.Count}";
        }
    }

    private SubtaskViewModel CreateSubtaskViewModel(Subtask subtask)
    {
        return new SubtaskViewModel(subtask, _db, RemoveSubtask, RefreshSubtasksSummary);
    }

    private void AddSubtask()
    {
        string title = NewSubtaskTitle.Trim();

        int id = _db.AddSubtask(_task.Id, title);
        Subtask subtask = new Subtask { Id = id, TaskId = _task.Id, Title = title };

        _task.Subtasks.Add(subtask);
        Subtasks.Add(CreateSubtaskViewModel(subtask));

        NewSubtaskTitle = "";
        RefreshSubtasksSummary();
    }

    private void RemoveSubtask(SubtaskViewModel subtask)
    {
        _task.Subtasks.RemoveAll(s => s.Id == subtask.Id);
        Subtasks.Remove(subtask);
        RefreshSubtasksSummary();
    }

    private void RefreshSubtasksSummary()
    {
        OnPropertyChanged(nameof(SubtasksButtonText));
    }

    private void Delete()
    {
        _db.DeleteTask(_task.Id);
        _onDeleted(this);
    }
}
