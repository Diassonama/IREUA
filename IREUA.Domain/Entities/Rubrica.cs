namespace IREUA.Domain.Entities;

public class Rubrica
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Titulo { get; private set; } = string.Empty;
    public string Conteudo { get; private set; } = string.Empty;
    public string? ReferenciaBiblica { get; private set; }
    public DateTimeOffset DataPublicacao { get; private set; }
    public Guid? AutorId { get; private set; }
    public bool Ativo { get; private set; } = true;
    public string? Categoria { get; private set; }

    // EF Core constructor
    private Rubrica() { }

    public static Rubrica Criar(
        string titulo,
        string conteudo,
        DateTimeOffset dataPublicacao,
        string? referenciaBiblica = null,
        Guid? autorId = null,
        string? categoria = null)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título é obrigatório.", nameof(titulo));
        if (string.IsNullOrWhiteSpace(conteudo))
            throw new ArgumentException("O conteúdo é obrigatório.", nameof(conteudo));

        return new Rubrica
        {
            Titulo = titulo.Trim(),
            Conteudo = conteudo.Trim(),
            DataPublicacao = dataPublicacao,
            ReferenciaBiblica = referenciaBiblica?.Trim(),
            AutorId = autorId,
            Categoria = categoria?.Trim(),
            Ativo = true
        };
    }

    public void Atualizar(string titulo, string conteudo, string? referenciaBiblica, string? categoria)
    {
        Titulo = titulo.Trim();
        Conteudo = conteudo.Trim();
        ReferenciaBiblica = referenciaBiblica?.Trim();
        Categoria = categoria?.Trim();
    }

    public void Desativar() => Ativo = false;
    public void Ativar() => Ativo = true;
}
