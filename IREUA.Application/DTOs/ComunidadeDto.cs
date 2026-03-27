using IREUA.Domain.Entities;

namespace IREUA.Application.DTOs;

public class GaleriaFotoDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Legenda { get; set; }
    public Guid ComunidadeId { get; set; }
}

public class UnidadeIgrejaDto
{
    public Guid Id { get; set; }
    public Guid ComunidadeId { get; set; }
    public string TipoUnidade { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? LiderResponsavel { get; set; }
    public string? EnderecoUnidade { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public int QtdMembros { get; set; }
    public string? HorarioCultosJson { get; set; }
}

public class ComunidadeDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Slogan { get; set; }
    public string? Descricao { get; set; }
    public int QtdPastores { get; set; }
    public int QtdProfetas { get; set; }
    public int QtdMembros { get; set; }
    public int CapacidadeAssentos { get; set; }
    public string? EnderecoCompleto { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public StatusFuncionamento Status { get; set; }
    public string? RedesSociaisJson { get; set; }
    public string? QrCodeDizimosUrl { get; set; }
    public DateTimeOffset DataCriacao { get; set; }
    public List<UnidadeIgrejaDto> Unidades { get; set; } = new();
    public List<GaleriaFotoDto> Fotos { get; set; } = new();
}

public class CriarComunidadeDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Slogan { get; set; }
    public string? Descricao { get; set; }
    public int QtdPastores { get; set; }
    public int QtdProfetas { get; set; }
    public int QtdMembros { get; set; }
    public int CapacidadeAssentos { get; set; }
    public string? EnderecoCompleto { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public StatusFuncionamento Status { get; set; } = StatusFuncionamento.Ativa;
    public string? RedesSociaisJson { get; set; }
    public string? QrCodeDizimosUrl { get; set; }
}

public class CriarUnidadeDto
{
    public Guid ComunidadeId { get; set; }
    public string TipoUnidade { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? LiderResponsavel { get; set; }
    public string? EnderecoUnidade { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public int QtdMembros { get; set; }
    public string? HorarioCultosJson { get; set; }
}

public class CriarGaleriaFotoDto
{
    public Guid ComunidadeId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Legenda { get; set; }
}
