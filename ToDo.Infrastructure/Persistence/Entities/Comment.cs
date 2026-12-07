namespace ToDo.Infrastructure.Persistence.Entities
{
    public class Comment : BaseAuditableEntity
    {
        public Guid ToDoItemId { get; set; }
        public ToDoItem ToDoItem { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public string Message { get; set; }
    }
}
