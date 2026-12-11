using ShoppingList_Core.Models;
using ShoppingList_Core.Services;
using ShoppingList_Core.ViewModels;

namespace ShoppingList_Tests;

[TestClass]
public class ViewModelTests
{
    private DatabaseService _db = null!;
    private MainViewModel _vm = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new DatabaseService("Data Source=:memory:");
        _vm = new MainViewModel(_db);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _db.Dispose();
    }

    private void AddTask(string title)
    {
        _vm.NewTaskTitle = title;
        _vm.AddTaskCommand.Execute(null);
    }

    [TestMethod]
    public void Команда_Добавления_НеДолжнаВыполняться_ПриПустомЗаголовке()
    {
        _vm.NewTaskTitle = "   ";

        Assert.IsFalse(_vm.AddTaskCommand.CanExecute(null));
    }

    [TestMethod]
    public void Команда_Добавления_ДолжнаВыполняться_ПриНепустомЗаголовке()
    {
        _vm.NewTaskTitle = "Молоко";

        Assert.IsTrue(_vm.AddTaskCommand.CanExecute(null));
    }

    [TestMethod]
    public void Задача_ДолжнаПоявитьсяВСпискеИБазе_ПослеДобавления()
    {
        AddTask("Молоко");

        Assert.AreEqual(1, _vm.Tasks.Count);
        Assert.AreEqual("Молоко", _vm.Tasks[0].Title);
        Assert.AreEqual(1, _db.GetTasks().Count);
    }

    [TestMethod]
    public void ПолеВвода_ДолжноОчиститься_ПослеДобавления()
    {
        AddTask("Молоко");

        Assert.AreEqual("", _vm.NewTaskTitle);
    }

    [TestMethod]
    public void Заголовок_ДолженОбрезатьсяПоКраям()
    {
        AddTask("  Молоко  ");

        Assert.AreEqual("Молоко", _vm.Tasks[0].Title);
    }

    [TestMethod]
    public void Задача_ДолжнаПолучитьВыбраннуюКатегорию()
    {
        _vm.SelectedCategory = _vm.CategoryList[1];

        AddTask("Порошок");

        Assert.AreEqual("Бытовое", _vm.Tasks[0].CategoryName);
        Assert.AreEqual(2, _db.GetTasks()[0].CategoryId);
    }

    [TestMethod]
    public void Задача_ДолжнаИсчезнутьИзСпискаИБазы_ПослеУдаления()
    {
        AddTask("Молоко");

        _vm.Tasks[0].DeleteCommand.Execute(null);

        Assert.AreEqual(0, _vm.Tasks.Count);
        Assert.AreEqual(0, _db.GetTasks().Count);
    }

    [TestMethod]
    public void Выполнение_ДолжноСохраняться_ВБазе()
    {
        AddTask("Молоко");

        _vm.Tasks[0].IsDone = true;

        Assert.IsTrue(_db.GetTasks()[0].IsDone);
    }

    [TestMethod]
    public void ОтменаВыполнения_ДолжнаСохраняться_ВБазе()
    {
        AddTask("Молоко");
        _vm.Tasks[0].IsDone = true;

        _vm.Tasks[0].IsDone = false;

        Assert.IsFalse(_db.GetTasks()[0].IsDone);
    }

    [TestMethod]
    public void Подзадача_ДолжнаПоявитьсяУЗадачи_ПослеДобавления()
    {
        AddTask("Молоко");
        TaskItemViewModel task = _vm.Tasks[0];

        task.NewSubtaskTitle = "Козье";
        task.AddSubtaskCommand.Execute(null);

        Assert.AreEqual(1, task.Subtasks.Count);
        Assert.AreEqual("", task.NewSubtaskTitle);
        Assert.AreEqual(1, _db.GetTasks()[0].Subtasks.Count);
    }

    [TestMethod]
    public void Подзадача_ДолжнаИсчезнуть_ПослеУдаления()
    {
        AddTask("Молоко");
        TaskItemViewModel task = _vm.Tasks[0];
        task.NewSubtaskTitle = "Козье";
        task.AddSubtaskCommand.Execute(null);

        task.Subtasks[0].DeleteCommand.Execute(null);

        Assert.AreEqual(0, task.Subtasks.Count);
        Assert.AreEqual(0, _db.GetTasks()[0].Subtasks.Count);
    }

    [TestMethod]
    public void ТекстКнопкиПодзадач_ДолженПоказыватьВыполненныеИзВсех()
    {
        AddTask("Молоко");
        TaskItemViewModel task = _vm.Tasks[0];
        task.NewSubtaskTitle = "Козье";
        task.AddSubtaskCommand.Execute(null);
        task.NewSubtaskTitle = "Коровье";
        task.AddSubtaskCommand.Execute(null);

        task.Subtasks[0].IsDone = true;

        Assert.AreEqual("▸ 1/2", task.SubtasksButtonText);
    }

    [TestMethod]
    public void Задачи_ДолжныЗагрузитьсяИзБазы_ПриСозданииViewModel()
    {
        _db.AddTask("Молоко", 1);
        _db.AddTask("Хлеб", 1);

        MainViewModel vm = new MainViewModel(_db);

        Assert.AreEqual(2, vm.Tasks.Count);
    }

    [TestMethod]
    public void Категория_ПоНеизвестномуId_ДолжнаБытьДругое()
    {
        Assert.AreEqual("Другое", Categories.GetById(999).Name);
    }
}
