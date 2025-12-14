using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.WebApi.Data;
using MyApp.WebApi.Models;
using MyApp.WebApi.ViewModels;
using AutoMapper;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public StudentsController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: api/students
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _context.Students.ToListAsync();
        return Ok(_mapper.Map<IEnumerable<Student>>(students));
    }

    // GET: api/students/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var entity = await _context.Students.FindAsync(id);
        if (entity == null) return NotFound();
        return Ok(_mapper.Map<StudentViewModel>(entity));
    }

    // POST: api/students
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudentViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var entity = _mapper.Map<Student>(model);
        _context.Students.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, _mapper.Map<StudentViewModel>(entity));
    }

    // PUT: api/students/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var entity = await _context.Students.FindAsync(id);
        if (entity == null) return NotFound();

        _mapper.Map(model, entity);
        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<StudentViewModel>(entity));
    }

    // DELETE: api/students/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Students.FindAsync(id);
        if (entity == null) return NotFound();

        _context.Students.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
