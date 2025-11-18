using System.ComponentModel.DataAnnotations;
using NoteManager.Data.Entity;

namespace NoteManager.DTO;

public class NoteDTO
{
    public Guid Id { get; set; }
    
    [Required(ErrorMessage = "El campo {0} es requerido.")]
    [Display(Name = "Título")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "El campo {0} es requerido.")]
    [Display(Name = "Contenido")]
    public string Content { get; set; }
    
    [Display(Name = "Fecha de creación")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [Required]
    [Display(Name = "Categoría")]
    public Guid CategoryId { get; set; }
    
    public Category? Category { get; set; }
}