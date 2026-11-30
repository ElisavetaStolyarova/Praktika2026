using GalleryBackend.Data;
using GalleryBackend.Endpoints;
using GalleryBackend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var storage = new ImageStorageService(builder.Environment);
builder.Services.AddSingleton(storage);
builder.Services.AddSingleton<ImageProcessorService>();

builder.Services.AddDbContext<AppDb>(o =>
    o.UseSqlite($"Data Source={Path.Combine(storage.DataDir, "gallery.db")}"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await AppDb.EnsureSchemaAsync(db);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storage.UploadDir),
    RequestPath = "/uploads"
});

app.MapImageEndpoints();

app.Run();
