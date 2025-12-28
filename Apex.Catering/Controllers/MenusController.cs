using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Apex.Catering.Data;
using Apex.Catering.Models;
using Apex.Catering.Dtos;

namespace Apex.Catering.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenusController : ControllerBase
{
    private readonly CateringDbContext _db;
    private readonly IMapper _mapper;

    public MenusController(CateringDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMenuDto dto)
    {
        var menu = new Menu { Title = dto.Title };
        _db.Menus.Add(menu);
        await _db.SaveChangesAsync();
        var result = _mapper.Map<MenuDto>(menu);
        return CreatedAtAction(nameof(Get), new { id = menu.Id }, result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var menu = await _db.Menus
            .Include(m => m.MenuFoodItems)
                .ThenInclude(mf => mf.FoodItem)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menu == null) return NotFound();

        return Ok(_mapper.Map<MenuDto>(menu));
    }

    [HttpPost("{menuId:int}/items/{foodItemId:int}")]
    public async Task<IActionResult> AddItem(int menuId, int foodItemId)
    {
        var menu = await _db.Menus.Include(m => m.MenuFoodItems).FirstOrDefaultAsync(m => m.Id == menuId);
        if (menu == null) return NotFound("Menu not found");

        var food = await _db.FoodItems.FindAsync(foodItemId);
        if (food == null) return NotFound("Food item not found");

        var exists = await _db.MenuFoodItems.FindAsync(menuId, foodItemId);
        if (exists != null) return BadRequest("Item already on menu");

        var mf = new MenuFoodItem { MenuId = menuId, FoodItemId = foodItemId };
        _db.MenuFoodItems.Add(mf);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{menuId:int}/items/{foodItemId:int}")]
    public async Task<IActionResult> RemoveItem(int menuId, int foodItemId)
    {
        var mf = await _db.MenuFoodItems.FindAsync(menuId, foodItemId);
        if (mf == null) return NotFound();

        _db.MenuFoodItems.Remove(mf);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var menus = await _db.Menus
            .Include(m => m.MenuFoodItems)
                .ThenInclude(mf => mf.FoodItem)
            .AsNoTracking()
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<MenuDto>>(menus));
    }
}
