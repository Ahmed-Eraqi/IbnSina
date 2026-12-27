using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Interfaces;

namespace Infrastructure.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private const long MaxFileBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly HashSet<string> AllowedFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "products",
        "banners"
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private readonly string _webRootPath;

    public LocalFileStorageService(string webRootPath)
    {
        _webRootPath = webRootPath;
    }

    public async Task<string> SaveImageAsync(Stream fileStream, string fileName, long fileSize, string folder)
    {
        string cleanFolder = (folder ?? "").Trim().ToLowerInvariant();
        if (!AllowedFolders.Contains(cleanFolder))
            throw new ArgumentException("Folder must be products or banners.");

        if (fileSize <= 0)
            throw new ArgumentException("Please choose an image file.");

        if (fileSize > MaxFileBytes)
            throw new ArgumentException("Image must be 5 MB or smaller.");

        string extension = Path.GetExtension(fileName ?? "").ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("Only JPG, PNG, and WebP images are allowed.");

        byte[] header = new byte[12];
        int bytesRead = 0;

        while (bytesRead < header.Length)
        {
            int read = await fileStream.ReadAsync(header.AsMemory(bytesRead, header.Length - bytesRead));
            if (read == 0)
                break;

            bytesRead += read;
        }

        if (!HasValidImageSignature(extension, header, bytesRead))
            throw new ArgumentException("The uploaded file is not a valid JPG, PNG, or WebP image.");

        string targetFolder = Path.Combine(_webRootPath, "images", cleanFolder);
        Directory.CreateDirectory(targetFolder);

        string safeFileName = $"{Guid.NewGuid():N}{extension}";
        string fullPath = Path.Combine(targetFolder, safeFileName);

        await using FileStream output = File.Create(fullPath);
        await output.WriteAsync(header.AsMemory(0, bytesRead));
        await fileStream.CopyToAsync(output);

        return $"/images/{cleanFolder}/{safeFileName}";
    }

    private static bool HasValidImageSignature(string extension, byte[] header, int bytesRead)
    {
        if (extension is ".jpg" or ".jpeg")
        {
            return bytesRead >= 3
                && header[0] == 0xFF
                && header[1] == 0xD8
                && header[2] == 0xFF;
        }

        if (extension == ".png")
        {
            return bytesRead >= 8
                && header[0] == 0x89
                && header[1] == 0x50
                && header[2] == 0x4E
                && header[3] == 0x47
                && header[4] == 0x0D
                && header[5] == 0x0A
                && header[6] == 0x1A
                && header[7] == 0x0A;
        }

        if (extension == ".webp")
        {
            return bytesRead >= 12
                && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;
        }

        return false;
    }
}
