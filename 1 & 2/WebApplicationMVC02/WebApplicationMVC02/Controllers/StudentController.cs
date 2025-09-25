using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVC02.Data;

namespace WebApplicationMVC02.Controllers
{
	public class StudentController : Controller
	{
		private readonly AppDbContext _context;

		public StudentController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public IActionResult ShowAll()
		{
			var students = _context.Students
				.Include(s => s.Department)
				.ToList();

			return View(students);
		}


		[HttpGet]
		public IActionResult ShowDetails(int id)
		{
			var student = _context.Students
				.Include(s => s.Department)
				.Include(s => s.StuCrsRes)
					.ThenInclude(sc => sc.Course)
				.FirstOrDefault(s => s.Id == id);

			if (student == null)
			{
				return NotFound();
			}

			return View(student);
		}


	}
}
