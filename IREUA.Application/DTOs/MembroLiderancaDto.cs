namespace IREUA.Application.DTOs;

public record MembroLiderancaDto(
    Guid Id,
    string Nome,
    string Cargo,
    int OrdemExibicao,
    string? FotoUrl,
    string? BiografiaCurta,
    RedesSociaisDto? RedesSociais
);

public record RedesSociaisDto(
    string? Instagram,
    string? Facebook,
    string? Twitter,
    string? LinkedIn
);

public record CriarMembroLiderancaDto(
    string Nome,
    string Cargo,
    int OrdemExibicao,
    string? BiografiaCurta,
    RedesSociaisDto? RedesSociais
);

public record AtualizarMembroLiderancaDto(
    string Nome,
    string Cargo,
    int OrdemExibicao,
    string? BiografiaCurta,
    RedesSociaisDto? RedesSociais
);
