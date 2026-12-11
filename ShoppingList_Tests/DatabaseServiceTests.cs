using Microsoft.Data.Sqlite;
using ShoppingList_Core.Models;
using ShoppingList_Core.Services;

namespace ShoppingList_Tests;

[TestClass]
public class DatabaseServiceTests
{
    private DatabaseService _db = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new DatabaseService("Data Source=:memory:");
    }

    [TestCleanup]
    public void Cleanup()
    {
        _db.Dispose();
    }

    [TestMethod]
    public void Список_ДолженБытьПустым_ПослеСозданияБазы()
    {
        Assert.AreEqual(0, _db.GetTasks().Count);
    }

    [TestMethod]
    public void Список_ДолженСодержатьОднуЗадачу_ПослеДобавления()
    {
        _db.AddTask("Молоко", 1);

        Assert.AreEqual(1, _db.GetTasks().Count);
    }

    [TestMethod]
    public void Список_ДолженСодержатьДвеЗадачи_ПослеДвухДобавлений()
    {
        _db.AddTask("Молоко", 1);
        _db.AddTask("Хлеб", 1);

        Assert.AreEqual(2, _db.GetTasks().Count);
    }

    [TestMethod]
    public void Задача_ДолженСохранитьЗаголовокИКатегорию_ПослеДобавления()
    {
        _db.AddTask("Хлеб", 2);

        TaskItem task = _db.GetTasks()[0];

        Assert.AreEqual("Хлеб", task.Title);
        Assert.AreEqual(2, task.CategoryId);
    }

    [TestMethod]
    public void Задача_ДолжнаБытьНевыполненной_ПослеДобавления()
    {
        _db.AddTask("Молоко", 1);

        Assert.IsFalse(_db.GetTasks()[0].IsDone);
    }

    [TestMethod]
    public void AddTask_ДолженВернутьIdДобавленнойЗадачи()
    {
        int id = _db.AddTask("Молоко", 1);

        Assert.AreEqual(id, _db.GetTasks()[0].Id);
    }

    [TestMethod]
    public void AddTask_ДолженВыброситьИсключение_ЕслиЗаголовокПустой()
    {
        Assert.ThrowsException<ArgumentException>(() => _db.AddTask("   ", 1));
    }

    [TestMethod]
    public void Задача_ДолжнаСтатьВыполненной_ПослеОбновления()
    {
        _db.AddTask("Молоко", 1);
        TaskItem task = _db.GetTasks()[0];

        task.IsDone = true;
        _db.UpdateTask(task);

        Assert.IsTrue(_db.GetTasks()[0].IsDone);
    }

    [TestMethod]
    public void Задача_ДолжнаСтатьНевыполненной_ПослеОтменыВыполнения()
    {
        _db.AddTask("Молоко", 1);
        TaskItem task = _db.GetTasks()[0];
        task.IsDone = true;
        _db.UpdateTask(task);

        task.IsDone = false;
        _db.UpdateTask(task);

        Assert.IsFalse(_db.GetTasks()[0].IsDone);
    }

    [TestMethod]
    public void Список_ДолженСодержатьНольЗадач_ПослеУдаления()
    {
        int id = _db.AddTask("Молоко", 1);

        _db.DeleteTask(id);

        Assert.AreEqual(0, _db.GetTasks().Count);
    }

    [TestMethod]
    public void Удаление_ДолжноУдалитьТолькоУказаннуюЗадачу()
    {
        int milk = _db.AddTask("Молоко", 1);
        _db.AddTask("Хлеб", 1);

        _db.DeleteTask(milk);

        List<TaskItem> tasks = _db.GetTasks();
        Assert.AreEqual(1, tasks.Count);
        Assert.AreEqual("Хлеб", tasks[0].Title);
    }

    [TestMethod]
    public void Задача_ДолжнаСодержатьОднуПодзадачу_ПослеДобавления()
    {
        int taskId = _db.AddTask("Молоко", 1);

        _db.AddSubtask(taskId, "Козье");

        List<Subtask> subtasks = _db.GetTasks()[0].Subtasks;
        Assert.AreEqual(1, subtasks.Count);
        Assert.AreEqual("Козье", subtasks[0].Title);
        Assert.AreEqual(taskId, subtasks[0].TaskId);
    }

    [TestMethod]
    public void Подзадачи_ДолжныПринадлежатьТолькоСвоейЗадаче()
    {
        int milk = _db.AddTask("Молоко", 1);
        int bread = _db.AddTask("Хлеб", 1);

        _db.AddSubtask(milk, "Козье");
        _db.AddSubtask(milk, "Коровье");
        _db.AddSubtask(bread, "Бородинский");

        List<TaskItem> tasks = _db.GetTasks();
        Assert.AreEqual(2, tasks.Single(t => t.Id == milk).Subtasks.Count);
        Assert.AreEqual(1, tasks.Single(t => t.Id == bread).Subtasks.Count);
    }

    [TestMethod]
    public void Подзадача_ДолжнаСтатьВыполненной_ПослеОбновления()
    {
        int taskId = _db.AddTask("Молоко", 1);
        _db.AddSubtask(taskId, "Козье");
        Subtask subtask = _db.GetTasks()[0].Subtasks[0];

        subtask.IsDone = true;
        _db.UpdateSubtask(subtask);

        Assert.IsTrue(_db.GetTasks()[0].Subtasks[0].IsDone);
    }

    [TestMethod]
    public void Задача_ДолжнаСодержатьНольПодзадач_ПослеУдаленияПодзадачи()
    {
        int taskId = _db.AddTask("Молоко", 1);
        int subtaskId = _db.AddSubtask(taskId, "Козье");

        _db.DeleteSubtask(subtaskId);

        Assert.AreEqual(0, _db.GetTasks()[0].Subtasks.Count);
    }

    [TestMethod]
    public void Подзадача_НеДолжнаДобавляться_ЕслиЗадачиНеСуществует()
    {
        Assert.ThrowsException<SqliteException>(() => _db.AddSubtask(999, "Козье"));
    }
}
