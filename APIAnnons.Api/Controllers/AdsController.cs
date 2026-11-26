using APIAnnons.Api.Data;
using APIAnnons.Api.DTOs;
using APIAnnons.Api.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIAnnons.Api.Controllers;

// Controller for ads: maps HTTP requests on /Ads to database operations
[ApiController]
[Route("[controller]")]
public class AdsController : ControllerBase
{
    private readonly AppDbContext _context;

    // The DbContext is injected by dependency injection
    public AdsController(AppDbContext context)
    {
        _context = context;
    }

    // Returns all ads, newest first, without tracking changes
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AdDto>>> GetAll()
    {
        var ads = await _context.Ads
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => ToDto(a))
            .ToListAsync();

        return Ok(ads);
    }

    // Returns one ad, or 404 if no ad has that id
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdDto>> GetById(int id)
    {
        var ad = await _context.Ads.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

        if (ad is null)
            return NotFound();

        return Ok(ToDto(ad));
    }

    // Creates an ad and returns 201 with a Location header pointing to the new resource
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AdDto>> Create(CreateAdDto dto)
    {
        var ad = new Ad
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Category = dto.Category,
            Location = dto.Location,
            CreatedAt = DateTime.UtcNow
        };

        _context.Ads.Add(ad);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ad.Id }, ToDto(ad));
    }

    // Replaces all fields of an ad, so the client must send every field
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateAdDto dto)
    {
        var ad = await _context.Ads.FindAsync(id);

        if (ad is null)
            return NotFound();

        ad.Title = dto.Title;
        ad.Description = dto.Description;
        ad.Price = dto.Price;
        ad.Category = dto.Category;
        ad.Location = dto.Location;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Removes an ad, or returns 404 if it does not exist
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var ad = await _context.Ads.FindAsync(id);

        if (ad is null)
            return NotFound();

        _context.Ads.Remove(ad);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Partially updates an ad: applies a JSON Patch to a copy, validates it, then saves
    [HttpPatch("{id:int}")]
    [Consumes("application/json-patch+json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, JsonPatchDocument<UpdateAdDto> patchDoc)
    {
        var ad = await _context.Ads.FindAsync(id);

        if (ad is null)
            return NotFound();

        var dto = new UpdateAdDto
        {
            Title = ad.Title,
            Description = ad.Description,
            Price = ad.Price,
            Category = ad.Category,
            Location = ad.Location
        };

        patchDoc.ApplyTo(dto, error => ModelState.AddModelError(string.Empty, error.ErrorMessage));

        if (!TryValidateModel(dto))
            return ValidationProblem(ModelState);

        ad.Title = dto.Title;
        ad.Description = dto.Description;
        ad.Price = dto.Price;
        ad.Category = dto.Category;
        ad.Location = dto.Location;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Maps the database entity to the response DTO, so internal fields stay hidden
    private static AdDto ToDto(Ad ad) => new()
    {
        Id = ad.Id,
        Title = ad.Title,
        Description = ad.Description,
        Price = ad.Price,
        Category = ad.Category,
        Location = ad.Location,
        CreatedAt = ad.CreatedAt
    };
}