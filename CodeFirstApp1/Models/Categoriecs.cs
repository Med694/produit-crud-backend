using System.Text.Json.Serialization;
namespace CodeFirstApp1.Models
{

    public partial class Categorie
    {
        public int Id { get; set; }
        public string? Nom { get; set; }

        [JsonIgnore]
        public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}
