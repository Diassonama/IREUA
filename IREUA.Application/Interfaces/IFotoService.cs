namespace IREUA.Application.Interfaces;

public interface IFotoService
{
    /// <summary>
    /// Saves a photo stream, resizing it automatically, and returns the public URL.
    /// </summary>
    Task<string> SalvarFotoAsync(Stream stream, string nomeArquivo, Guid referenciaId);
}
