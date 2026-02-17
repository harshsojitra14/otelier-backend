using Microsoft.EntityFrameworkCore;
using Otelier.Api.Models;

namespace Otelier.Api.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	public DbSet<Hotel> Hotels => Set<Hotel>();
	public DbSet<Booking> Bookings => Set<Booking>();
}
