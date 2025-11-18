using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NoteManager.Core;
using NoteManager.Data;
using NoteManager.Data.Entity;
using NoteManager.DTO;
using NoteManager.Service.Abstraction;

namespace NoteManager.Service.Implemetation;

public class NoteService : INoteService
{
    private readonly DataContext _context;
    private readonly IMapper _mapper;

    public NoteService(DataContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Response<NoteDTO>> CreateAsync(NoteDTO dto)
    {
        try
        {
            Note note = _mapper.Map<Note>(dto);
            note.Id = Guid.NewGuid();

            await _context.Notes.AddAsync(note);
            await _context.SaveChangesAsync();

            return Response<NoteDTO>.Success(_mapper.Map<NoteDTO>(note), "Nota creada correctamente");
        }
        catch (Exception e)
        {
            return Response<NoteDTO>.Failure(e, "No se pudo crear la nota");
        }
    }

    public async Task<Response<object>> DeleteAsync(Guid id)
    {
        try
        {
            Note? note = await _context.Notes.FindAsync(id);
            if (note == null)
            {
                return Response<object>.Failure("La nota con el id especificado no existe");
            }

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

            return Response<object>.Success(_mapper.Map<NoteDTO>(note), "Nota eliminada correctamente");
        }
        catch (Exception e)
        {
            return Response<object>.Failure(e, "No se pudo elimiar la nota");
        }
    }

    public async Task<Response<NoteDTO>> UpdateAsync(NoteDTO dto)
    {
        try
        {
            Note? note = await _context.Notes.FindAsync(dto.Id);
            if (note == null)
            {
                return Response<NoteDTO>.Failure("La nota con el id especificado no existe");
            }

            note.Title = dto.Title;
            note.Content = dto.Content;
            note.CategoryId = dto.CategoryId;
            note.CreatedAt = dto.CreatedAt;
            note.Category = dto.Category;

            _context.Notes.Update(note);
            await _context.SaveChangesAsync();

            return Response<NoteDTO>.Success(_mapper.Map<NoteDTO>(note), "Nota actualizada correctamente");
        }
        catch (Exception e)
        {
            return Response<NoteDTO>.Failure(e, "No se pudo actualizar la nota");
        }
    }

    public async Task<Response<List<NoteDTO>>>? GetAllAsync()
    {
        try
        {
            List<Note> notes = await _context.Notes
                .Include(n => n.Category)
                .ToListAsync();

            if (notes == null)
            {
                return Response<List<NoteDTO>>.Failure("No se encontraron notas");
            }

            List<NoteDTO> notesDto = _mapper.Map<List<NoteDTO>>(notes);
            return Response<List<NoteDTO>>.Success(notesDto, "Notas obtenidas correctamente");
        }
        catch (Exception e)
        {
            return Response<List<NoteDTO>>.Failure("No se pudieron obtener las notas");
        }
    }

    public async Task<Response<NoteDTO>?> GetByIdAsync(Guid id)
    {
        try
        {
            Note? note = await _context.Notes.FindAsync(id);
            if (note == null)
            {
                return Response<NoteDTO>.Failure("La nota con el id especificado no existe");
            }

            NoteDTO noteDto = _mapper.Map<NoteDTO>(note);
            return Response<NoteDTO>.Success(noteDto, "Nota obtenida correctamente");
        }
        catch (Exception e)
        {
            return Response<NoteDTO>.Failure("No se pudo obtener la nota");
        }
    }

    public async Task<Response<List<SelectListItem>>> GetCategoriesForSelect()
    {
        try
        {
            List<SelectListItem> list = await _context.Categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToListAsync();
            
            return Response<List<SelectListItem>>.Success(list, "Categorias obtenidas correctamente");
        }
        catch (Exception e)
        {
            return Response<List<SelectListItem>>.Failure("No se pudieron obtener las categorias para el select");
        }
    }
}