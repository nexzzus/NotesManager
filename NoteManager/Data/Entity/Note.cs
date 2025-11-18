using System.ComponentModel.DataAnnotations;

namespace NoteManager.Data.Entity;

public class Note
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public string Title { get; set; }
    
    [Required]
    public string Content { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [Required]
    public Guid CategoryId { get; set; }
    
    public Category Category { get; set; }
}