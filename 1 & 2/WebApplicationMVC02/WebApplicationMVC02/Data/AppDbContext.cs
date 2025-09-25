using Microsoft.EntityFrameworkCore;
using WebApplicationMVC02.Models;

namespace WebApplicationMVC02.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
	 
		public DbSet<Department> Departments { get; set; }
		public DbSet<Teacher> Teachers { get; set; }
		public DbSet<Course> Courses { get; set; }
		public DbSet<Student> Students { get; set; }
		public DbSet<StuCrsRes> StuCrsRes { get; set; }
		 

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Primary Key مركب
			modelBuilder.Entity<StuCrsRes>()
				.HasKey(sc => new { sc.StudentId, sc.CourseId });

			modelBuilder.Entity<StuCrsRes>()
				.HasOne(sc => sc.Student)
				.WithMany(s => s.StuCrsRes)
				.HasForeignKey(sc => sc.StudentId)
				.OnDelete(DeleteBehavior.NoAction); 

			modelBuilder.Entity<StuCrsRes>()
				.HasOne(sc => sc.Course)
				.WithMany(c => c.StuCrsRes)
				.HasForeignKey(sc => sc.CourseId)
				.OnDelete(DeleteBehavior.NoAction); 
		}
	}

}
