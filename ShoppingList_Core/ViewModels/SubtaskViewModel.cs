using System.Windows.Input;
using ShoppingList_Core.Models;
using ShoppingList_Core.Services;

namespace ShoppingList_Core.ViewModels;

public class SubtaskViewModel : ObservableObject
{
    private readonly Subtask _subtask;
    private readonly IDatabaseService _db;
    private readonly Action<SubtaskViewModel> _onDeleted;
    private readonly Action _onDoneChanged;

    public SubtaskViewModel(
        Subtask subtask,
        IDatabaseService db,
        Action<SubtaskViewModel> onDeleted,
        Action onDoneChanged)
    {
        _subtask = subtask;
        _db = db;
        _onDeleted = onDeleted;
        _onDoneChanged = onDoneChanged;

        DeleteCommand = new RelayCommand(Delete);
    }

    public ICommand DeleteCommand { get; }

    public int Id => _subtask.Id;

    public string Title => _subtask.Title;

    public bool IsDone
    {
        get => _subtask.IsDone;
        set
        {
            if (_subtask.IsDone == value)
            {
                return;
            }

            _subtask.IsDone = value;
            _db.UpdateSubtask(_subtask);
            OnPropertyChanged();
            _onDoneChanged();
        }
    }

    private void Delete()
    {
        _db.DeleteSubtask(_subtask.Id);
        _onDeleted(this);
    }
}
