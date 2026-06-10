namespace NoteMaster.API.Infrastructure.Entities
{
    public class Note
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public Guid? TagId { get; set; }
        public Tag? Tag { get; set; } = default!;
        public string Payload { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
