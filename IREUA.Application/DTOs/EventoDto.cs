namespace IREUA.Application.DTOs;

public record EventoDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    DateTimeOffset DataInicio,
    DateTimeOffset? DataFim,
    string? Local,
    bool Recorrente
);

public record CriarEventoDto(
    string Titulo,
    string? Descricao,
    DateTimeOffset DataInicio,
    DateTimeOffset? DataFim,
    string? Local,
    bool Recorrente
);

public record AtualizarEventoDto(
    string Titulo,
    string? Descricao,
    DateTimeOffset DataInicio,
    DateTimeOffset? DataFim,
    string? Local
);
