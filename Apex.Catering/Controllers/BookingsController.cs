using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Apex.Catering.Data;
using Apex.Catering.Models;
using Apex.Catering.Dtos;

namespace Apex.Catering.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly CateringDbContext _db;
    private readonly IMapper _mapper;

    public BookingsController(CateringDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // ⭐ CREATE BOOKING
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingDto dto)
    {
        var menu = await _db.Menus.FindAsync(dto.MenuId);
        if (menu == null)
            return BadRequest("Menu not found");

        var booking = new FoodBooking
        {
            ClientReferenceId = dto.ClientReferenceId,
            MenuId = dto.MenuId,
            Quantity = dto.Quantity,
            OrderedAt = DateTime.UtcNow
        };

        _db.FoodBookings.Add(booking);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = booking.Id }, new { foodBookingId = booking.Id });
    }

    // ⭐ GET BOOKING BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var booking = await _db.FoodBookings
            .Include(b => b.Menu)
            .ThenInclude(m => m.MenuFoodItems)
            .ThenInclude(mf => mf.FoodItem)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound();

        return Ok(_mapper.Map<BookingDto>(booking));
    }

    // ⭐ LIST BOOKINGS
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var bookings = await _db.FoodBookings
            .Include(b => b.Menu)
            .ThenInclude(m => m.MenuFoodItems)
            .ThenInclude(mf => mf.FoodItem)
            .AsNoTracking()
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<BookingDto>>(bookings));
    }

    // ⭐ UPDATE BOOKING
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
    {
        var booking = await _db.FoodBookings.FindAsync(id);
        if (booking == null)
            return NotFound();

        booking.Quantity = dto.Quantity;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ⭐ CANCEL BOOKING
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _db.FoodBookings.FindAsync(id);
        if (booking == null)
            return NotFound();

        booking.IsCancelled = true;
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
