namespace ToDo.Infrastructure.Persistence.Entities
{
    public class ToDoItemTag
    {
        public Guid Id { get; set; }
        public Guid ToDoItemId { get; set; }
        public ToDoItem ToDoItem { get; set; }

        public Guid TagId { get; set; }
        public Tag Tag { get; set; }
    }
}
