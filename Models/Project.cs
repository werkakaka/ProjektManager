using System.ComponentModel.DataAnnotations;

namespace ProjektManager.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj nazwę projektu")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków")]
        [Display(Name = "Nazwa projektu")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Opis może mieć max 500 znaków")]
        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Podaj datę rozpoczęcia")]
        [DataType(DataType.Date)]
        [Display(Name = "Data rozpoczęcia")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Termin")]
        public DateTime? Deadline { get; set; }

        // klucz obcy do kategorii
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz kategorię")]
        [Display(Name = "Kategoria")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // jeden projekt ma wiele zadań
        public List<ProjectTask> Tasks { get; set; } = new();
    }
}