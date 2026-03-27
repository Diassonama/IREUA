using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;

namespace IREUA.Application.Services;

public class RubricaService : IRubricaService
{
    private readonly IRubricaRepository _repository;

    public RubricaService(IRubricaRepository repository) => _repository = repository;

    public async Task<RubricasPaginadasDto> ObterRubricasPaginadasAsync(int pagina, int tamanhoPagina, string? categoria = null)
    {
        var total = await _repository.TotalAtivosAsync(categoria);
        var items = await _repository.ObterTodosAtivosAsync(pagina, tamanhoPagina, categoria);
        var totalPaginas = (int)Math.Ceiling((double)total / tamanhoPagina);

        var resumos = items.Select(r => new RubricaResumoDto(
            r.Id,
            r.Titulo,
            GerarResumo(r.Conteudo, 200),
            r.ReferenciaBiblica,
            r.DataPublicacao,
            r.Categoria
        ));

        return new RubricasPaginadasDto(resumos, total, pagina, totalPaginas);
    }

    public async Task<RubricaDto?> ObterPorIdAsync(Guid id)
    {
        var rubrica = await _repository.ObterPorIdAsync(id);
        return rubrica is null ? null : MapearParaDto(rubrica);
    }

    public async Task<RubricaDto?> ObterDestaqueDoDiaAsync()
    {
        var rubrica = await _repository.ObterDestaqueDoDiaAsync();
        return rubrica is null ? null : MapearParaDto(rubrica);
    }

    public async Task<RubricaDto> CriarAsync(CriarRubricaDto dto)
    {
        var rubrica = Rubrica.Criar(
            dto.Titulo,
            dto.Conteudo,
            dto.DataPublicacao,
            dto.ReferenciaBiblica,
            categoria: dto.Categoria
        );
        await _repository.AdicionarAsync(rubrica);
        return MapearParaDto(rubrica);
    }

    public async Task<RubricaDto?> AtualizarAsync(Guid id, AtualizarRubricaDto dto)
    {
        var rubrica = await _repository.ObterPorIdAsync(id);
        if (rubrica is null) return null;
        rubrica.Atualizar(dto.Titulo, dto.Conteudo, dto.ReferenciaBiblica, dto.Categoria);
        await _repository.AtualizarAsync(rubrica);
        return MapearParaDto(rubrica);
    }

    public async Task<bool> DesativarAsync(Guid id)
    {
        var rubrica = await _repository.ObterPorIdAsync(id);
        if (rubrica is null) return false;
        rubrica.Desativar();
        await _repository.AtualizarAsync(rubrica);
        return true;
    }

    private static RubricaDto MapearParaDto(Rubrica r) =>
        new(r.Id, r.Titulo, r.Conteudo, r.ReferenciaBiblica, r.DataPublicacao, r.Categoria, r.Ativo);

    private static string GerarResumo(string conteudo, int maxChars)
    {
        var textoLimpo = System.Text.RegularExpressions.Regex.Replace(conteudo, "<.*?>", string.Empty);
        return textoLimpo.Length <= maxChars ? textoLimpo : textoLimpo[..maxChars].TrimEnd() + "...";
    }
}
