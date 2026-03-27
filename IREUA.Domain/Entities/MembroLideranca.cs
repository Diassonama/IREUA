namespace IREUA.Domain.Entities;

public class MembroLideranca
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; } = string.Empty;
    public string Cargo { get; private set; } = string.Empty;
    public int OrdemExibicao { get; private set; }
    public string? FotoUrl { get; private set; }
    public string? BiografiaCurta { get; private set; }
    public string? RedesSociaisJson { get; private set; }
    public bool Ativo { get; private set; } = true;

    private MembroLideranca() { }

    public static MembroLideranca Criar(
        string nome,
        string cargo,
        int ordemExibicao,
        string? fotoUrl = null,
        string? biografiaCurta = null,
        string? redesSociaisJson = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(cargo))
            throw new ArgumentException("O cargo é obrigatório.", nameof(cargo));

        return new MembroLideranca
        {
            Nome = nome.Trim(),
            Cargo = cargo.Trim(),
            OrdemExibicao = ordemExibicao,
            FotoUrl = fotoUrl,
            BiografiaCurta = biografiaCurta?.Trim(),
            RedesSociaisJson = redesSociaisJson
        };
    }

    public void Atualizar(string nome, string cargo, int ordemExibicao, string? biografiaCurta, string? redesSociaisJson)
    {
        Nome = nome.Trim();
        Cargo = cargo.Trim();
        OrdemExibicao = ordemExibicao;
        BiografiaCurta = biografiaCurta?.Trim();
        RedesSociaisJson = redesSociaisJson;
    }

    public void AtualizarFoto(string fotoUrl) => FotoUrl = fotoUrl;
    public void Desativar() => Ativo = false;
}
