using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using NoteManager.Core;
using NoteManager.DTO;
using NoteManager.Service.Abstraction;

namespace NoteManager.Controllers;

public class CategoryController : Controller
{
  private readonly ICategoryService _categoryService;
    private readonly INotyfService _notyfService;

    public CategoryController(ICategoryService categoryService, INotyfService notyfService)
    {
        _categoryService = categoryService;
        _notyfService = notyfService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        Response<List<CategoryDTO>> response = await _categoryService.GetAllAsync()!;
        return View(response.Result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryDTO dto)
    {
        if (!ModelState.IsValid)
        {
            _notyfService.Error("Complete los campos correctamente.");
            return View(dto);
        }

        Response<CategoryDTO> response = await _categoryService.CreateAsync(dto);
        if (!response.isSuccess)
        {
            _notyfService.Error(response.Message);
            return View(dto);
        }
        
        _notyfService.Success(response.Message);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] Guid id)
    {
        Response<CategoryDTO>? response = await _categoryService.GetByIdAsync(id);
        if (!response.isSuccess)
        {
            _notyfService.Error(response.Message);
            return RedirectToAction("Index");
        }
        return View(response.Result);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CategoryDTO dto)
    {
        if (!ModelState.IsValid)
        {
            _notyfService.Error("Complete los campos correctamente.");
            return View(dto);
        }
        
        Response<CategoryDTO> response = await _categoryService.UpdateAsync(dto);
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
        Response<object> respone = await _categoryService.DeleteAsync(id);
        if (!respone.isSuccess)
        {
            _notyfService.Error(respone.Message);
            return RedirectToAction("Index");
        }
        
        _notyfService.Success(respone.Message);
        return RedirectToAction("Index");
    }
}