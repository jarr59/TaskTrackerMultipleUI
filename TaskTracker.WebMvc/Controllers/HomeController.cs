using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;
using TaskTracker.Application.Features.CreateTask;
using TaskTracker.Domain.Entities;
using TaskTracker.WebMvc.Models;

namespace TaskTracker.WebMvc.Controllers
{
    public class HomeController(CreateTaskHandler createTaskHandler) : Controller
    {
        public IActionResult Index()
        {
            return View(new IndexViewModel() { TaskDetails = [] });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskModel model)
        {
            CreateTaskCommand command = new(Description: model.Description, Status: model.Status);

            TaskEntity result = await createTaskHandler.Handle(command);

            return Json(new { success = true, model = result, errors = new List<string>() });
        }
    }
}
