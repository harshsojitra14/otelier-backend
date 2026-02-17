namespace Otelier.Api.Models;

public class Booking
{
	public Guid Id { get; set; } = Guid.NewGuid();

	public Guid HotelId { get; set; }

	public string GuestName { get; set; } = string.Empty;

	public DateTime CheckInDate { get; set; }

	public DateTime CheckOutDate { get; set; }

	public string CreatedBy { get; set; } = string.Empty;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public Hotel? Hotel { get; set; }
}
