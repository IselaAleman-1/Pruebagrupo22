using Microsoft.AspNetCore.Mvc;
using Pruebagrupo22.Data;
using Pruebagrupo22.Models;

namespace Pruebagrupo22.Controllers
{
    public class TareasController : Controller
    {
        private readonly DataContext _dataContext;

        public TareasController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public IActionResult Index()
        {
            var tareas = _dataContext.Tareas.ToList();
            return View(tareas);
        }

        [HttpGet]
        public IActionResult Nuevo(TareaEntity newObj)
        {
            _dataContext.Tareas.Add(newObj);
            _dataContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
