using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace LeonidaScoutAPI.Services;

// saves the photos in the photos container of my Azure storage account
// based on the Azure Blob Storage quickstart for .NET
// https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet
public class BlobPhotoStorage : IPhotoStorage
{
    private readonly BlobContainerClient _container;

    public BlobPhotoStorage(IConfiguration configuration)
    {
        _container = new BlobContainerClient(configuration["Storage:ConnectionString"], "photos");
    }

    public async Task<string> SaveAsync(IFormFile photo, string fileName)
    {
        var blob = _container.GetBlobClient(fileName);

        using (var stream = photo.OpenReadStream())
        {
            await blob.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = photo.ContentType }
            });
        }

        return blob.Uri.ToString();
    }

    public async Task DeleteAsync(string photoUrl)
    {
        var fileName = Path.GetFileName(new Uri(photoUrl).LocalPath);
        await _container.GetBlobClient(fileName).DeleteIfExistsAsync();
    }
}
