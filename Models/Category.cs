using System.ComponentModel.DataAnnotations;

namespace ProjektManager.Models
{
    // kategoria projektu
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj nazwę kategorii")]
        [StringLength(50, ErrorMessage = "Nazwa może mieć max 50 znaków")]
        [Display(Name = "Nazwa")]
        public string Name { get; set; } = string.Empty;

        // jedna kategoria ma wiele projektów
        public List<Project> Projects { get; set; } = new();
    }
}