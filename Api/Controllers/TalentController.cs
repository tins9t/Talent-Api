using Application.Services;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using TalentApi.TransferModels;

namespace TalentApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TalentController : ControllerBase
{
    private readonly TalentService _talentService;
    private readonly DocumentService _documentService;

    public TalentController(TalentService talentService, DocumentService documentService)
    {
        _talentService = talentService;
        _documentService = documentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var talents = await _talentService.GetTalentsAsync();
        return Ok(talents);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var talent = await _talentService.GetTalentByIdAsync(id);
        if (talent == null) return NotFound();

        var dto = new TalentDto
        {
            Id = talent.Id,
            Name = talent.Name,
            Title = talent.Title,
            ProfileText = talent.ProfileText,
            Email = talent.Email,
            Phone = talent.Phone,
            City = talent.City,
            Country = talent.Country,
            Github = talent.Github,
            Linkedin = talent.Linkedin
        };

        return Ok(dto);
    }

    [HttpGet("{id}/documents")]
    public async Task<IActionResult> GetDocuments(Guid id)
    {
        var documents = await _documentService.GetDocumentsAsync(id);
        return Ok(documents);
    }

    [HttpGet("{id}/documents/{documentId}")]
    public async Task<IActionResult> GetDocument(Guid id, Guid documentId)
    {
        var document = await _documentService.GetDocumentByIdAsync(id, documentId);
        if (document == null) return NotFound();
        return Ok(document);
    }
}