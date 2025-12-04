using System;
using AndriykoVol.TaskPlanner.Domain.Models.Enums; // Підключаємо наші Enums

public class WorkItem
{
    public DateTime CreationDate { get; set; }
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }
    public Complexity Complexity { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }

    public override string ToString()
    {
        // Використовуємо рядкову інтерполяцію [cite: 187]
        // Формат дати dd.MM.yyyy [cite: 188]
        // Пріоритет у нижньому регістрі (ToLower()) [cite: 189, 190]
        return $"{Title}: due {DueDate:dd.MM.yyyy}, {Priority.ToString().ToLower()} priority.";
    }
}