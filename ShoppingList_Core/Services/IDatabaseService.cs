using ShoppingList_Core.Models;

namespace ShoppingList_Core.Services;

public interface IDatabaseService
{
    
    int AddTask(string title, int categoryId);

    
    int AddSubtask(int taskId, string title);

    
    List<TaskItem> GetTasks();

    void UpdateTask(TaskItem task);
    void UpdateSubtask(Subtask subtask);

    
    void DeleteTask(int taskId);
    void DeleteSubtask(int subtaskId);
}
