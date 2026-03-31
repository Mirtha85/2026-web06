using Microsoft.AspNetCore.Mvc;
using GNstyle_n.Models;

public class ClienteController : Controller
{
    private readonly GNstyleDbContext _context;

    public ClienteController(GNstyleDbContext context)
    {
        _context = context;
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();

            TempData["ok"] = "Guardado con éxito, bienvenido";

            return RedirectToAction("Create");
        }

        return View(cliente);
    }
}