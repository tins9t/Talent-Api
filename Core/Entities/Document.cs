namespace Core.Entities;

public class Document
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Content { get; set; }
    public Guid TalentId { get; set; }
}