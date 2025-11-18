using AspNetCoreHero.ToastNotification;
using Microsoft.EntityFrameworkCore;
using NoteManager.Core;
using NoteManager.Data;
using NoteManager.Service.Abstraction;
using NoteManager.Service.Implemetation;

namespace NoteManager;

public static class CustomConfig
{
    public static WebApplicationBuilder AddCustomConfigure(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<DataContext>(op =>
        {
            op.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection"));
        });
        
        builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
        
        builder.Services.AddNotyf(config =>
        {
            config.DurationInSeconds = 3;
            config.IsDismissable = true;
            config.Position = NotyfPosition.BottomRight;
        });
        
        AddService(builder);
        
        return builder;
    }

    public static WebApplicationBuilder AddService(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<INoteService, NoteService>();
        builder.Services.AddScoped<ICategoryService, CategoryService>();

        return builder;
    }
}