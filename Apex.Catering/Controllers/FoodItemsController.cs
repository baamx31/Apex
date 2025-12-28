using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Apex.Catering.Data;
using Apex.Catering.Models;
using Apex.Catering.Dtos;

namespace Apex.Catering.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodItemsController : ControllerBase
{
    private readonly CateringDbContext _db;
    private readonly IMapper _mapper;

    public FoodItemsController(CateringDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodItemDto>>> GetAll()
    {
        var items = await _db.FoodItems.AsNoTracking().ToListAsync();
        return Ok(_mapper.Map<IEnumerable<FoodItemDto>>(items));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FoodItemDto>> Get(int id)
    {
        var item = await _db.FoodItems.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(_mapper.Map<FoodItemDto>(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFoodItemDto dto)
    {
        var entity = _mapper.Map<FoodItem>(dto);
        _db.FoodItems.Add(entity);
        await _db.SaveChangesAsync();
        var resultDto = _mapper.Map<FoodItemDto>(entity);
        return CreatedAtAction(nameof(Get), new { id = entity.Id }, resultDto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateFoodItemDto dto)
    {
        var item = await _db.FoodItems.FindAsync(id);
        if (item == null) return NotFound();
        _mapper.Map(dto, item);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.FoodItems.FindAsync(id);
        if (item == null) return NotFound();
        _db.FoodItems.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
