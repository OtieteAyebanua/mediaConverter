using Microsoft.AspNetCore.Mvc;

namespace mediaConverter.MediaServices
{
    public interface IImageService
    {
        Task<FileContentResult> CompressPNGAsync(IFormFile image);
        Task<FileContentResult> CompressJPGAsync(IFormFile image);
    }
}
