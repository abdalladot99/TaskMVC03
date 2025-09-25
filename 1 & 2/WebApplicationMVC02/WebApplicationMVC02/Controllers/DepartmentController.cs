using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplicationMVC02.Data;
using WebApplicationMVC02.Models;
using WebApplicationMVC02.ViewModel;

namespace WebApplicationMVC02.Controllers
{
	public class DepartmentController : Controller
	{
		private readonly AppDbContext _dbContext;

		public DepartmentController(AppDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public IActionResult ShowAll()
		{
 			return View(_dbContext.Departments.ToList());
		}

 		public IActionResult ShowDetails(int id)
		{
			var dept = _dbContext.Departments.FirstOrDefault(d => d.Id == id);
			if (dept == null)
			{
				return NotFound();
			}
			return View(dept);
		}

 		[HttpGet]
		public IActionResult Add()
		{
			return View();
		}

 		[HttpPost]
		public IActionResult Add(Department dept)
		{
			if (ModelState.IsValid)
			{
				// في الواقع هيتحفظ في Database
 				_dbContext.Departments.Add(dept);
				_dbContext.SaveChanges();
				return RedirectToAction("ShowAll");
			}
			return View(dept);
		}


		public IActionResult ShowDepartmentDetails(int id)
		{
			var dept = _dbContext.Departments.FirstOrDefault(d => d.Id == id);
			if (dept == null)
				return NotFound();

			var deptStudents = _dbContext.Students.Where(s => s.DepartmentId == id).ToList();

			var vm = new DepartmentDetailsViewModel
			{
				DepartmentName = dept.Name,
				StudentsAbove25 = deptStudents
					.Where(s => s.Age > 25)
					.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
					.ToList(),
				DepartmentState = deptStudents.Count > 50 ? "Main" : "Branch"
			};

			return View(vm);
		}
	}
}
