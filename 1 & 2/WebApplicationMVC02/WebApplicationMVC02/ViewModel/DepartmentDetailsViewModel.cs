using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplicationMVC02.ViewModel
{
	public class DepartmentDetailsViewModel
	{
		public string DepartmentName { get; set; }
		public List<SelectListItem> StudentsAbove25 { get; set; }
		public string DepartmentState { get; set; }
	}
}
