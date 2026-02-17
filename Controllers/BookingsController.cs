using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Otelier.Api.Data;
using Otelier.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace Otelier.Api.Controllers;

[ApiController]
[Route("api/hotels/{hotelId}/[controller]")]
public class BookingsController : ControllerBase
{
	private readonly AppDbContext _context;

	public BookingsController(AppDbContext context)
	{
		_context = context;
	}

	// GET: api/hotels/{hotelId}/bookings
	[HttpGet]
	public async Task<IActionResult> GetBookings(
		Guid hotelId,
		[FromQuery] DateTime? startDate,
		[FromQuery] DateTime? endDate)
	{
		var query = _context.Bookings
			.Where(b => b.HotelId == hotelId)
			.AsQueryable();

		if (startDate.HasValue)
			query = query.Where(b => b.CheckInDate >= startDate.Value);

		if (endDate.HasValue)
			query = query.Where(b => b.CheckOutDate <= endDate.Value);

		var bookings = await query.ToListAsync();

		return Ok(bookings);
	}

	// POST: api/hotels/{hotelId}/bookings
	[Authorize]

	[HttpPost]
	public async Task<IActionResult> CreateBooking(
		Guid hotelId,
		[FromBody] Booking booking)
	{
		var hotelExists = await _context.Hotels.AnyAsync(h => h.Id == hotelId);

		if (!hotelExists)
			return NotFound("Hotel not found");

		// Conflict check
		var conflict = await _context.Bookings.AnyAsync(b =>
			b.HotelId == hotelId &&
			booking.CheckInDate < b.CheckOutDate &&
			booking.CheckOutDate > b.CheckInDate);

		if (conflict)
			return BadRequest("Booking dates conflict with existing booking.");

		booking.HotelId = hotelId;
		booking.CreatedBy = "manual-test"; // Later from JWT

		_context.Bookings.Add(booking);
		await _context.SaveChangesAsync();

		return Ok(booking);
	}
}
