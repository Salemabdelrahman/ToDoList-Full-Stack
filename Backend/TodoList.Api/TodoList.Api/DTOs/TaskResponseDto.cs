namespace TodoList.Api.DTOs
{
    // This DTO can be used to shape the response when returning task data to the client.
    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        //public DateTime CreatedAt { get; set; }
    }
}
