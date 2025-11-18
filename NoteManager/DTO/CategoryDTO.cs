using System.ComponentModel.DataAnnotations;

namespace NoteManager.DTO;

public class CategoryDTO
{
    public Guid Id { get; set; }
    
    [Required]
    [Display(Name = "Nombre")]
    public string Name { get; set; }
    
    [Display(Name = "Descripción")]
    public string? Description { get; set; }
}