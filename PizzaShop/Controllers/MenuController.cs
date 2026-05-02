using Microsoft.AspNetCore.Mvc;
using PizzaShop.Data;

namespace PizzaShop.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;

        // This is Dependency Injection. We inject the database context here.
        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // This maps to the /Menu URL path
        public IActionResult Index()
        {
            var pizzas = _context.Pizzas.ToList(); // Equivalent to a SELECT * FROM query
            return View(pizzas);
        }
    }
}