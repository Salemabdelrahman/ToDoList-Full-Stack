namespace domain.ToDos;

public class ToDo
{
    // Configration for EF Core
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public bool IsCompleted { get; set; }
}