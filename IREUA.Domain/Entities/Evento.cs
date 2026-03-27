namespace IREUA.Domain.Entities;

public class Evento
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public DateTimeOffset DataInicio { get; private set; }
    public DateTimeOffset? DataFim { get; private set; }
    public string? Local { get; private set; }
    public bool Ativo { get; private set; } = true;
    public bool Recorrente { get; private set; }

    private Evento() { }

    public static Evento Criar(
        string titulo,
        DateTimeOffset dataInicio,
        string? descricao = null,
        DateTimeOffset? dataFim = null,
        string? local = null,
        bool recorrente = false)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título é obrigatório.", nameof(titulo));

        return new Evento
        {
            Titulo = titulo.Trim(),
            DataInicio = dataInicio,
            Descricao = descricao?.Trim(),
            DataFim = dataFim,
            Local = local?.Trim(),
            Recorrente = recorrente
        };
    }

    public void Atualizar(string titulo, string? descricao, DateTimeOffset dataInicio, DateTimeOffset? dataFim, string? local)
    {
        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        DataInicio = dataInicio;
        DataFim = dataFim;
        Local = local?.Trim();
    }

    public void Desativar() => Ativo = false;
}
