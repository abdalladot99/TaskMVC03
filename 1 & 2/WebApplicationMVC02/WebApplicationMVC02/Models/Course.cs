namespace WebApplicationMVC02.Models
{
	public class Course
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public int Degree { get; set; }
		public int MinDegree { get; set; }

		public int DepartmentId { get; set; }
		public Department Department { get; set; }

		// Navigation
		public ICollection<Teacher> Teachers { get; set; }
		public ICollection<StuCrsRes> StuCrsRes { get; set; }
	}
}
