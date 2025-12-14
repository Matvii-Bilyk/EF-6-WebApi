using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.WebApi.Data;
using MyApp.WebApi.Models;
using MyApp.WebApi.ViewModels;
using AutoMapper;

[Route("api/[controller]")]
[ApiController]
public class AssignmentsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public AssignmentsController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var assignments = await _context.Assignments.ToListAsync();
        return Ok(_mapper.Map<IEnumerable<Assignment>>(assignments));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var entity = await _context.Assignments.FindAsync(id);
        if (entity == null) return NotFound();
        return Ok(_mapper.Map<AssignmentViewModel>(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AssignmentViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var entity = _mapper.Map<Assignment>(model);
        _context.Assignments.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, _mapper.Map<AssignmentViewModel>(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AssignmentViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var entity = await _context.Assignments.FindAsync(id);
        if (entity == null) return NotFound();

        _mapper.Map(model, entity);
        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<AssignmentViewModel>(entity));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Assignments.FindAsync(id);
        if (entity == null) return NotFound();

        _context.Assignments.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
