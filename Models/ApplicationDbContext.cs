using Microsoft.EntityFrameworkCore;

namespace VehicleRentalSystem.Models
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options) { }

			
	}
}
