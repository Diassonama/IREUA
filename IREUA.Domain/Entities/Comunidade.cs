namespace IREUA.Domain.Entities;

public enum StatusFuncionamento { Ativa, EmReforma, Planeada }

public class Comunidade
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string? Slogan { get; set; }
    public string? Descricao { get; set; }

    // Estatísticas e Liderança
    public int QtdPastores { get; set; }
    public int QtdProfetas { get; set; }
    public int QtdMembros { get; set; }
    public int CapacidadeAssentos { get; set; }

    // Localização
    public string? EnderecoCompleto { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    // Gestão e Social
    public StatusFuncionamento Status { get; set; } = StatusFuncionamento.Ativa;
    public string? RedesSociaisJson { get; set; }
    public string? QrCodeDizimosUrl { get; set; }
    public DateTimeOffset DataCriacao { get; set; } = DateTimeOffset.Now;

    // Navegação
    public virtual ICollection<UnidadeIgreja> Unidades { get; set; } = new List<UnidadeIgreja>();
    public virtual ICollection<GaleriaFoto> Fotos { get; set; } = new List<GaleriaFoto>();
}

public class UnidadeIgreja
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ComunidadeId { get; set; }
    public string TipoUnidade { get; set; } = string.Empty; // Ministerio, Centro, Congregacao
    public string Nome { get; set; } = string.Empty;
    public string? LiderResponsavel { get; set; }

    public string? EnderecoUnidade { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public int QtdMembros { get; set; }
    public string? HorarioCultosJson { get; set; }

    public virtual Comunidade Comunidade { get; set; } = null!;
}

public class GaleriaFoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Url { get; set; } = string.Empty;
    public string? Legenda { get; set; }
    public Guid ComunidadeId { get; set; }
    public virtual Comunidade Comunidade { get; set; } = null!;
}
