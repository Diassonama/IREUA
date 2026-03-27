namespace IREUA.Application.DTOs;

public record RubricaDto(
    Guid Id,
    string Titulo,
    string Conteudo,
    string? ReferenciaBiblica,
    DateTimeOffset DataPublicacao,
    string? Categoria,
    bool Ativo
);

public record RubricaResumoDto(
    Guid Id,
    string Titulo,
    string ResumoConteudo,
    string? ReferenciaBiblica,
    DateTimeOffset DataPublicacao,
    string? Categoria
);

public record CriarRubricaDto(
    string Titulo,
    string Conteudo,
    DateTimeOffset DataPublicacao,
    string? ReferenciaBiblica,
    string? Categoria
);

public record AtualizarRubricaDto(
    string Titulo,
    string Conteudo,
    string? ReferenciaBiblica,
    string? Categoria
);

public record RubricasPaginadasDto(
    IEnumerable<RubricaResumoDto> Items,
    int TotalItens,
    int PaginaAtual,
    int TotalPaginas
);
