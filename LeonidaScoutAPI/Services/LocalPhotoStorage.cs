namespace LeonidaScoutAPI.Services;

// saves the photos in wwwroot/uploads, on Azure this can be swapped for blob storage
public class LocalPhotoStorage : IPhotoStorage
{
    private readonly string _folder;

    public LocalPhotoStorage(IWebHostEnvironment environment)
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        _folder = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(_folder);
    }

    public async Task<string> SaveAsync(IFormFile photo, string fileName)
    {
        var path = Path.Combine(_folder, fileName);

        using (var stream = File.Create(path))
        {
            await photo.CopyToAsync(stream);
        }

        return "/uploads/" + fileName;
    }

    public Task DeleteAsync(string photoUrl)
    {
        // GetFileName so a url can't point outside the uploads folder
        var path = Path.Combine(_folder, Path.GetFileName(photoUrl));

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }
}
