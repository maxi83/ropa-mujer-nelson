using System.Text.Json;
using NelsonTienda.Models;
namespace NelsonTienda.Services;
public class ProductoStore {
 private readonly string path=Path.Combine(AppContext.BaseDirectory,"Data","productos.json");
 private readonly object gate=new();
 public List<Producto> Listar(){lock(gate){Directory.CreateDirectory(Path.GetDirectoryName(path)!);if(!File.Exists(path)){var demo=new List<Producto>{new(){Id=1,Nombre="Vestido floral",Categoria="Vestidos",Precio=35000,Stock=8,Talles="S,M,L",Colores="Rosa,Blanco"},new(){Id=2,Nombre="Blusa clásica",Categoria="Blusas",Precio=24000,Stock=12,Talles="S,M,L,XL",Colores="Blanco,Negro"},new(){Id=3,Nombre="Jean recto",Categoria="Pantalones",Precio=42000,Stock=6,Talles="36,38,40,42",Colores="Azul"}};Guardar(demo);}return JsonSerializer.Deserialize<List<Producto>>(File.ReadAllText(path))??new();}}
 public void Guardar(List<Producto> items){Directory.CreateDirectory(Path.GetDirectoryName(path)!);File.WriteAllText(path,JsonSerializer.Serialize(items,new JsonSerializerOptions{WriteIndented=true}));}
 public void Crear(Producto p){lock(gate){var l=Listar();p.Id=l.Count==0?1:l.Max(x=>x.Id)+1;l.Add(p);Guardar(l);}}
 public void Actualizar(Producto p){lock(gate){var l=Listar();var i=l.FindIndex(x=>x.Id==p.Id);if(i>=0){l[i]=p;Guardar(l);}}}
 public void Eliminar(int id){lock(gate){var l=Listar();l.RemoveAll(x=>x.Id==id);Guardar(l);}}
}