using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;

namespace mediaConverter.MediaServices
{
    public class ImageService : IImageService
    {
        public Task<FileContentResult> CompressJPGAsync(IFormFile image)
        {
            throw new NotImplementedException();
        }

        public async Task<FileContentResult> CompressPNGAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
                throw new ArgumentException("No file provided");

            if (!image.FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Only PNG images are supported");

            await using var inputStream = new MemoryStream();
            await image.CopyToAsync(inputStream);
            inputStream.Position = 0;

            using var img = await Image.LoadAsync(inputStream);

            var encoder = new PngEncoder { CompressionLevel = PngCompressionLevel.BestCompression };

            await using var outputStream = new MemoryStream();
            await img.SaveAsync(outputStream, encoder);
            outputStream.Position = 0;

            return new FileContentResult(outputStream.ToArray(), "image/png")
            {
                FileDownloadName =
                    Path.GetFileNameWithoutExtension(image.FileName) + "_compressed.png",
            };
        }
    }
}
