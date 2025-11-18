using AutoMapper;
using NoteManager.Data.Entity;
using NoteManager.DTO;

namespace NoteManager.Core;

public class AutoMapperProfile: Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Note, NoteDTO>().ReverseMap();
        
        CreateMap<Category, CategoryDTO>().ReverseMap();
    }
}