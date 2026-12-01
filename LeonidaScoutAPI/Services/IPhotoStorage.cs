namespace LeonidaScoutAPI.Services;

public interface IPhotoStorage
{
    // returns the url to show the photo
    Task<string> SaveAsync(IFormFile photo, string fileName);
    Task DeleteAsync(string photoUrl);
}
