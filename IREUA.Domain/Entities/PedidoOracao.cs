namespace IREUA.Domain.Entities;

public class PedidoOracao
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string NomeSolicitante { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string Pedido { get; private set; } = string.Empty;
    public DateTimeOffset DataEnvio { get; private set; } = DateTimeOffset.UtcNow;
    public bool Atendido { get; private set; }

    private PedidoOracao() { }

    public static PedidoOracao Criar(string nomeSolicitante, string pedido, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(nomeSolicitante))
            throw new ArgumentException("O nome é obrigatório.", nameof(nomeSolicitante));
        if (string.IsNullOrWhiteSpace(pedido))
            throw new ArgumentException("O pedido é obrigatório.", nameof(pedido));

        return new PedidoOracao
        {
            NomeSolicitante = nomeSolicitante.Trim(),
            Pedido = pedido.Trim(),
            Email = email?.Trim().ToLowerInvariant()
        };
    }

    public void MarcarComoAtendido() => Atendido = true;
}
