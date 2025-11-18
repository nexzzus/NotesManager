using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NoteManager.Core;
using NoteManager.Data;
using NoteManager.Data.Entity;
using NoteManager.DTO;
using NoteManager.Service.Abstraction;

namespace NoteManager.Service.Implemetation;

public class CategoryService: ICategoryService
{
    private readonly DataContext _context;
    private readonly IMapper _mapper;

    public CategoryService(DataContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Response<CategoryDTO>> CreateAsync(CategoryDTO dto)
    {
        try
        {
            Category category =  _mapper.Map<Category>(dto);
            category.Id = Guid.NewGuid();
            
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

           return Response<CategoryDTO>.Success(_mapper.Map<CategoryDTO>(category), "Nota creada correctamente");
        }
        catch (Exception e)
        {
            return Response<CategoryDTO>.Failure(e, "No se pudo crear la categoría");
        }
    }

    public async Task<Response<object>> DeleteAsync(Guid id)
    {
        try
        {
            Category? category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return Response<object>.Failure("La categoría con el id especificado no existe");
            }
            
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Response<object>.Success(_mapper.Map<CategoryDTO>(category), "Categoría eliminada correctamente");
        }
        catch (Exception e)
        {
            return Response<object>.Failure(e, "No se pudo elimiar la categoría");
        }
    }

    public async Task<Response<CategoryDTO>> UpdateAsync(CategoryDTO dto)
    {
        try
        {
            Category? category = await _context.Categories.FindAsync(dto.Id);
            if (category == null)
            {
                return Response<CategoryDTO>.Failure("La categoría con el id especificado no existe");
            }
            
            category.Id = dto.Id;
            category.Name = dto.Name;
            category.Description = dto.Description;
            
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return Response<CategoryDTO>.Success(_mapper.Map<CategoryDTO>(category), "Categoría actualizada correctamente");
        }
        catch (Exception e)
        {
            return Response<CategoryDTO>.Failure(e, "No se pudo actualizar la categoría");
        }
    }

    public async Task<Response<List<CategoryDTO>>>? GetAllAsync()
    {
        try
        {
            List<Category> categories = await _context.Categories.ToListAsync();

            if (categories == null)
            {
                return Response<List<CategoryDTO>>.Failure("No se encontraron categorías");
            }
            
            List<CategoryDTO> categorysDto = _mapper.Map<List<CategoryDTO>>(categories);
            return Response<List<CategoryDTO>>.Success(categorysDto, "Categorías obtenidas correctamente");
        }
        catch (Exception e)
        {
            return Response<List<CategoryDTO>>.Failure("No se pudieron obtener las categorías");
        }
    }

    public async Task<Response<CategoryDTO>?> GetByIdAsync(Guid id)
    {
        try
        {
            Category? category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return Response<CategoryDTO>.Failure("La categoría con el id especificado no existe");
            }
            
            CategoryDTO categoryDto = _mapper.Map<CategoryDTO>(category);
            return Response<CategoryDTO>.Success(categoryDto, "Categoría obtenida correctamente");
        }
        catch (Exception e)
        {
            return Response<CategoryDTO>.Failure("No se pudo obtener la categoría");
        }
    }
}