namespace Core.Entities;

public class Talent
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Title { get; set; }
    public string ProfileText { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string? Github { get; set; }
    public string? Linkedin { get; set; }
    public List<Document> Documents { get; set; } = new();
}