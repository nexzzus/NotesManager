using NoteManager.Core;
using NoteManager.DTO;

namespace NoteManager.Service.Abstraction;

public interface ICategoryService
{
    Task<Response<CategoryDTO>> CreateAsync(CategoryDTO dto);
    Task<Response<object>> DeleteAsync(Guid id);
    Task<Response<CategoryDTO>> UpdateAsync(CategoryDTO dto);
    Task<Response<List<CategoryDTO>>>? GetAllAsync();
    Task<Response<CategoryDTO>?> GetByIdAsync(Guid id);
}