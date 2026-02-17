using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Otelier.Api.Data;
using Otelier.Api.Models;

namespace Otelier.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
	private readonly AppDbContext _context;

	public HotelsController(AppDbContext context)
	{
		_context = context;
	}

	// POST: api/hotels
	[HttpPost]
	public async Task<IActionResult> CreateHotel([FromBody] Hotel hotel)
	{
		_context.Hotels.Add(hotel);
		await _context.SaveChangesAsync();

		return CreatedAtAction(nameof(GetHotelById), new { id = hotel.Id }, hotel);
	}

	// GET: api/hotels/{id}
	[HttpGet("{id}")]
	public async Task<IActionResult> GetHotelById(Guid id)
	{
		var hotel = await _context.Hotels
			.Include(h => h.Bookings)
			.FirstOrDefaultAsync(h => h.Id == id);

		if (hotel == null)
			return NotFound();

		return Ok(hotel);
	}

	// GET: api/hotels
	[HttpGet]
	public async Task<IActionResult> GetAllHotels()
	{
		var hotels = await _context.Hotels.ToListAsync();
		return Ok(hotels);
	}
}
