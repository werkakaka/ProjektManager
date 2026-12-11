using System.ComponentModel.DataAnnotations;

namespace ProjektManager.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Komentarz nie może być pusty")]
        [StringLength(300, MinimumLength = 2, ErrorMessage = "Komentarz musi mieć od 2 do 300 znaków")]
        [Display(Name = "Treść")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Data dodania")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // email zalogowanego użytkownika
        [Display(Name = "Autor")]
        public string? Author { get; set; }

        public int ProjectTaskId { get; set; }
        public ProjectTask? ProjectTask { get; set; }
    }
}