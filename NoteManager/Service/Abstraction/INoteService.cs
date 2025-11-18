using Microsoft.AspNetCore.Mvc.Rendering;
using NoteManager.Core;
using NoteManager.DTO;

namespace NoteManager.Service.Abstraction;

public interface INoteService
{
    Task<Response<NoteDTO>> CreateAsync(NoteDTO dto);
    Task<Response<object>> DeleteAsync(Guid id);
    Task<Response<NoteDTO>> UpdateAsync(NoteDTO dto);
    Task<Response<List<NoteDTO>>>? GetAllAsync();
    Task<Response<NoteDTO>?> GetByIdAsync(Guid id);
    Task<Response<List<SelectListItem>>> GetCategoriesForSelect();
}