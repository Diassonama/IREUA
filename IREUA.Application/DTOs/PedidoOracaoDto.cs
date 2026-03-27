namespace IREUA.Application.DTOs;

public record PedidoOracaoDto(
    Guid Id,
    string NomeSolicitante,
    string Pedido,
    DateTimeOffset DataEnvio,
    bool Atendido
);

public record CriarPedidoOracaoDto(
    string NomeSolicitante,
    string Pedido,
    string? Email
);
