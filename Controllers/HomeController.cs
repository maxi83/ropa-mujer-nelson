using Microsoft.AspNetCore.Mvc;
using NelsonTienda.Services;
namespace NelsonTienda.Controllers;
public class HomeController(ProductoStore store):Controller {public IActionResult Index(string? categoria){var items=store.Listar();ViewBag.Categorias=items.Select(x=>x.Categoria).Distinct().OrderBy(x=>x).ToList();ViewBag.Categoria=categoria;return View(string.IsNullOrWhiteSpace(categoria)?items:items.Where(x=>x.Categoria==categoria).ToList());}}