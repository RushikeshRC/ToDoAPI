namespace ToDo.Infrastructure.Persistence.Entities
{
    public class Tag : BaseAuditableEntity
    {
        public string Name { get; set; }
        public string ColorCode { get; set; }

        public ICollection<ToDoItemTag> ToDoItemTags { get; set; }
    }
}
