using System.ComponentModel.DataAnnotations;
namespace NelsonTienda.Models;
public class Producto {
 public int Id {get;set;}
 [Required, StringLength(100)] public string Nombre {get;set;}="";
 [StringLength(1000)] public string Descripcion {get;set;}="";
 [Required] public string Categoria {get;set;}="Vestidos";
 [Range(0,100000000)] public decimal Precio {get;set;}
 [Range(0,100000)] public int Stock {get;set;}
 public string Talles {get;set;}="S,M,L";
 public string Colores {get;set;}="";
 [Url] public string? ImagenUrl {get;set;}
}