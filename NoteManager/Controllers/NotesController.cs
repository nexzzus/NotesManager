using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using NoteManager.Core;
using NoteManager.DTO;
using NoteManager.Service.Abstraction;

namespace NoteManager.Controllers;

public class NotesController : Controller
{
    private readonly INoteService _noteService;
    private readonly INotyfService _notyfService;

    public NotesController(INoteService noteService, INotyfService notyfService)
    {
        _noteService = noteService;
        _notyfService = notyfService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        Response<List<NoteDTO>> response = await _noteService.GetAllAsync()!;
        
        return View(response.Result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var dto = new NoteWebDTO()
        {
            Categories = (await _noteService.GetCategoriesForSelect()).Result
        };
        
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(NoteWebDTO dto)
    {
        if (!ModelState.IsValid)
        {
            _notyfService.Error("Complete los campos correctamente.");
            dto.Categories = (await _noteService.GetCategoriesForSelect()).Result;
            return View(dto);
        }

        Response<NoteDTO> response = await _noteService.CreateAsync(dto);
        if (!response.isSuccess)
        {
            _notyfService.Error(response.Message);
            dto.Categories = (await _noteService.GetCategoriesForSelect()).Result;
            return View(dto);
        }
        
        _notyfService.Success(response.Message);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] Guid id)
    {
        Response<NoteDTO>? response = await _noteService.GetByIdAsync(id);
        if (!response.isSuccess)
        {
            _notyfService.Error(response.Message);
            return RedirectToAction("Index");
        }

        NoteDTO note = response.Result!;
        NoteWebDTO dto = new NoteWebDTO()
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            CategoryId = note.CategoryId,
            CreatedAt = note.CreatedAt,
            Categories = (await _noteService.GetCategoriesForSelect()).Result,
        };
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(NoteWebDTO dto)
    {
        if (!ModelState.IsValid)
        {
            _notyfService.Error("Complete los campos correctamente.");
            return View(dto);
        }
        
        Response<NoteDTO> response = await _noteService.UpdateAsync(dto);
        if (!response.isSuccess)
        {
            _notyfService.Error(response.Message);
            return View(dto);
        }
        
        _notyfService.Success(response.Message);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        Response<object> respone = await _noteService.DeleteAsync(id);
        if (!respone.isSuccess)
        {
            _notyfService.Error(respone.Message);
            return RedirectToAction("Index");
        }
        
        _notyfService.Success(respone.Message);
        return RedirectToAction("Index");
    }
}