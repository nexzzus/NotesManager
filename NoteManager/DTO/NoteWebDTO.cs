using Microsoft.AspNetCore.Mvc.Rendering;

namespace NoteManager.DTO;

public class NoteWebDTO: NoteDTO
{
    public List<SelectListItem>? Categories { get; set; } = new();
}