using Microsoft.AspNetCore.Mvc;
using Practitioners.Api.Dtos;
using Practitioners.Api.Models;

namespace Practitioners.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PractitionersController : ControllerBase
{
    private readonly IPractitionerService _svc;
    public PractitionersController(IPractitionerService svc) => _svc = svc;

    // GET api/practitioners/{id}?format=fhir|plain
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] string format = "fhir")
    {
        var p = await _svc.GetByIdAsync(id);
        if (p is null) return NotFound();
        return format.Equals("plain", StringComparison.OrdinalIgnoreCase)
            ? Ok(p)
            : Ok(FhirPractitionerMapper.ToFhir(p));
    }

    private OkObjectResult Ok(Practitioner? p)
    {
        throw new NotImplementedException();
    }

    // GET api/practitioners?firstName=&lastName=&speciality=&isActive=&q=&_count=&_offset=
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? firstName,
        [FromQuery] string? lastName,
        [FromQuery] string? speciality,
        [FromQuery] bool? isActive,
        [FromQuery] string? q,           // полнотекстовый поиск
        [FromQuery] int _count = 20,
        [FromQuery] int _offset = 0)
    {
        if (_count is < 1 or > 100) _count = 20;
        var (items, total) = await _svc.SearchAsync(firstName, lastName, speciality, isActive, q, _count, _offset);
        return Ok(FhirPractitionerMapper.ToFhirBundle(items, total, _offset, _count));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PractitionerCreateDto dto)
    {
        var p = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, FhirPractitionerMapper.ToFhir(p));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PractitionerUpdateDto dto)
    {
        var (result, p) = await _svc.UpdateAsync(id, dto);
        return result switch
        {
            UpdateResult.NotFound => NotFound(),
            UpdateResult.Conflict => Conflict(new { message = "Version mismatch" }),
            _ => Ok(FhirPractitionerMapper.ToFhir(p!))
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _svc.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}