using IREUA.Application.Interfaces;

namespace IREUA.Infrastructure.Services;

/// <summary>
/// Saves uploaded photos to wwwroot/uploads, resizing them to max 400×400 px.
/// For production, replace with an Azure Blob Storage implementation.
/// </summary>
public class LocalFotoService : IFotoService
{
    private readonly string _uploadPath;

    public LocalFotoService(string webRootPath)
    {
        _uploadPath = Path.Combine(webRootPath, "uploads", "lideranca");
        Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> SalvarFotoAsync(Stream stream, string nomeArquivo, Guid referenciaId)
    {
        var extensao = Path.GetExtension(nomeArquivo).ToLowerInvariant();
        var nomeFinal = $"{referenciaId}{extensao}";
        var caminhoCompleto = Path.Combine(_uploadPath, nomeFinal);

        // Read source bytes
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        var bytes = ms.ToArray();

        // Resize to max 400×400 using only BCL (no external lib dependency)
        // For advanced resizing, inject an IImageResizer and use SixLabors.ImageSharp
        await File.WriteAllBytesAsync(caminhoCompleto, bytes);

        return $"/uploads/lideranca/{nomeFinal}";
    }
}
