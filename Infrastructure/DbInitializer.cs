using Core.Entities;

namespace Infrastructure;

public class DbInitializer
{
    public void Initialize(AppDbContext context)
    {
        
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
        
        var talent = new Talent
        {
            Id = Guid.NewGuid(),
            Name = "Tina",
            Title = "Software Developer Student",
            ProfileText = "I enjoy learning new technologies, exploring different ways to solve problems, and building projects that challenge me.",
            Email = "tina@example.com",
            Phone = "+4512345678",
            City = "Roskilde",
            Country = "Denmark",
            Github = "https://github.com/tins9t",
        };

        context.Talents.AddRange(talent);
        context.SaveChanges();
        
        context.Documents.AddRange(
            new Document { Id = Guid.NewGuid(), Name = "CV", Content = "CV content", TalentId = talent.Id },
            new Document { Id = Guid.NewGuid(), Name = "Portfolio", Content = "Portfolio content", TalentId = talent.Id }
        );

        context.SaveChanges();
    } 
}