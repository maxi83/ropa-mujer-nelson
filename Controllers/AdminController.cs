using Microsoft.AspNetCore.Mvc;
using NelsonTienda.Models;
using NelsonTienda.Services;
namespace NelsonTienda.Controllers;
// DEMO: proteger con autenticación antes de exponer en internet.
public class AdminController(ProductoStore store):Controller {
 public IActionResult Index()=>View(store.Listar());
 public IActionResult Crear()=>View("Editar",new Producto());
 [HttpPost,ValidateAntiForgeryToken] public IActionResult Crear(Producto producto){if(!ModelState.IsValid)return View("Editar",producto);store.Crear(producto);return RedirectToAction(nameof(Index));}
 public IActionResult Editar(int id){var p=store.Listar().FirstOrDefault(x=>x.Id==id);return p==null?NotFound():View(p);}
 [HttpPost,ValidateAntiForgeryToken] public IActionResult Editar(Producto producto){if(!ModelState.IsValid)return View(producto);store.Actualizar(producto);return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public IActionResult Eliminar(int id){store.Eliminar(id);return RedirectToAction(nameof(Index));}
}