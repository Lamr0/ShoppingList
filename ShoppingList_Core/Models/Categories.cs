namespace ShoppingList_Core.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Color { get; set; } = "";

    public override string ToString() => Name;
}

public static class Categories
{
    public const int OtherId = 3;

    public static IReadOnlyList<Category> All { get; } = new List<Category>
    {
        new Category { Id = 1, Name = "Продукты", Color = "#4CAF50" },
        new Category { Id = 2, Name = "Бытовое",  Color = "#2196F3" },
        new Category { Id = OtherId, Name = "Другое", Color = "#9E9E9E" }
    };

    /// <summary>Возвращает категорию по Id, а если такой нет - категорию «Другое».</summary>
    public static Category GetById(int id)
    {
        foreach (Category category in All)
        {
            if (category.Id == id)
            {
                return category;
            }
        }
        return All[OtherId - 1];
    }
}
