using mediaConverter.MediaServices;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController] // Optional, for API controllers
public class CompressImagesController : ControllerBase
{
    private readonly IImageService _repo;

    public CompressImagesController(IImageService repo)
    {
        _repo = repo;
    }

    [HttpPost("compress-png")]
    public async Task<IActionResult> CompressImage([FromForm] IFormFile uploadedImage)
    {
        if (uploadedImage == null || uploadedImage.Length == 0) 
            return BadRequest("No file uploaded.");

        try
        {
            var compressedFile = await _repo.CompressPNGAsync(uploadedImage);

            return File(
                compressedFile.FileContents,
                compressedFile.ContentType,
                compressedFile.FileDownloadName
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Compression failed. Please try a valid file.");
        }
    }
}
