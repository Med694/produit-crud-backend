using System.Text.Json.Serialization;
namespace CodeFirstApp1.Models
{

    public partial class Produit
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public decimal Prix { get; set; }
        public int Quantite { get; set; }

        public int CategorieId { get; set; }

        [JsonIgnore]
        public virtual Categorie? Categorie { get; set; }
    }
}


