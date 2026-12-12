using Dapper;
using Microsoft.Data.Sqlite;
using ShoppingList_Core.Models;

namespace ShoppingList_Core.Services;

public class DatabaseService : IDatabaseService, IDisposable
{
    private readonly SqliteConnection _connection;

    public DatabaseService(string connectionString)
    {
        _connection = new SqliteConnection(connectionString);
        _connection.Open();

        _connection.Execute("PRAGMA foreign_keys = ON;");
        CreateTables();
    }

    private void CreateTables()
    {
        _connection.Execute(
            "CREATE TABLE IF NOT EXISTS Tasks (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "Title TEXT NOT NULL, " +
            "IsDone INTEGER NOT NULL DEFAULT 0, " +
            "CategoryId INTEGER NOT NULL DEFAULT 3)");

        _connection.Execute(
            "CREATE TABLE IF NOT EXISTS Subtasks (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "TaskId INTEGER NOT NULL, " +
            "Title TEXT NOT NULL, " +
            "IsDone INTEGER NOT NULL DEFAULT 0, " +
            "FOREIGN KEY (TaskId) REFERENCES Tasks(Id) ON DELETE CASCADE)");
    }

    public int AddTask(string title, int categoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return _connection.ExecuteScalar<int>(
            "INSERT INTO Tasks (Title, CategoryId) VALUES (@title, @categoryId); " +
            "SELECT last_insert_rowid();",
            new { title, categoryId });
    }

    public int AddSubtask(int taskId, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return _connection.ExecuteScalar<int>(
            "INSERT INTO Subtasks (TaskId, Title) VALUES (@taskId, @title); " +
            "SELECT last_insert_rowid();",
            new { taskId, title });
    }

    public List<TaskItem> GetTasks()
    {
        List<TaskItem> tasks = _connection
            .Query<TaskItem>("SELECT Id, Title, IsDone, CategoryId FROM Tasks ORDER BY Id")
            .ToList();

        ILookup<int, Subtask> subtasksByTask = _connection
            .Query<Subtask>("SELECT Id, TaskId, Title, IsDone FROM Subtasks ORDER BY Id")
            .ToLookup(s => s.TaskId);

        foreach (TaskItem task in tasks)
        {
            task.Subtasks = subtasksByTask[task.Id].ToList();
        }

        return tasks;
    }

    public void UpdateTask(TaskItem task)
    {
        _connection.Execute(
            "UPDATE Tasks SET Title = @Title, IsDone = @IsDone, CategoryId = @CategoryId " +
            "WHERE Id = @Id", 
            new { task.Title, task.IsDone, task.CategoryId, task.Id });
    }

    public void UpdateSubtask(Subtask subtask)
    {
        _connection.Execute(
            "UPDATE Subtasks SET Title = @Title, IsDone = @IsDone WHERE Id = @Id",
            new { subtask.Title, subtask.IsDone, subtask.Id });
    }

    public void DeleteTask(int taskId)
    {
        _connection.Execute("DELETE FROM Tasks WHERE Id = @taskId", new { taskId });
    }

    public void DeleteSubtask(int subtaskId)
    {
        _connection.Execute("DELETE FROM Subtasks WHERE Id = @subtaskId", new { subtaskId });
    }

    public void Dispose()
    {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
