public class TaskItem
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Priority { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; }

    public TaskItem(string title, string description, string priority, string deadline)
    {
        Title = title;
        Description = description;
        Priority = priority;
        Deadline = deadline;
        IsCompleted = false;
    }
}