namespace NoteMaster.API.Infrastructure.Entities
{
    public class Movimentation
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public MovimentationType Type { get; set; }
        public Guid UserId { get; set; }
    }

    public enum MovimentationType
    {
        Entry,
        Exit
    }
}
