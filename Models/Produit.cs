using System.ComponentModel.DataAnnotations;

namespace GestionProduit.Models
{
    public class Produit
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }= 0.0m;
        public DateTime CreatedAt { get; set; }
    }
}
