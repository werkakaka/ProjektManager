using System.ComponentModel.DataAnnotations;
using Microsoft.CodeAnalysis;

namespace ProjektManager.Models
{
    // statusy zadania
    public enum ProjectTaskStatus
    {
        [Display(Name = "Do zrobienia")]
        DoZrobienia,
        [Display(Name = "W trakcie")]
        WTrakcie,
        [Display(Name = "Zakończone")]
        Zakonczone
    }

    public class ProjectTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj tytuł zadania")]
        [StringLength(100, ErrorMessage = "Tytuł może mieć max 100 znaków")]
        [Display(Name = "Tytuł")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Display(Name = "Status")]
        public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.DoZrobienia;

        [Range(1, 5, ErrorMessage = "Priorytet musi być od 1 do 5")]
        [Display(Name = "Priorytet (1-5)")]
        public int Priority { get; set; } = 3;

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz projekt")]
        [Display(Name = "Projekt")]
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        // jedno zadanie ma wiele komentarzy
        public List<Comment> Comments { get; set; } = new();
    }
}