using Desafio.Api.Api.Contratos;
using Desafio.Api.Aplicacao;
using Desafio.Api.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Api.Controllers;

[ApiController]
[Route("beneficiarios")]
[Produces("application/json")]
public class BeneficiariosController(BeneficiarioServico servico) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<BeneficiarioResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Criar([FromBody] CriarBeneficiarioRequest request, CancellationToken cancellationToken)
    {
        var dados = new BeneficiarioRequestDados(
            request.NomeCompleto, request.Cpf, request.DataNascimento,
            request.PlanoId, StatusBeneficiario.ATIVO);

        var beneficiario = await servico.CriarAsync(dados, cancellationToken);

        return CreatedAtAction(nameof(Obter), new { id = beneficiario.Id }, beneficiario);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<BeneficiarioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken cancellationToken)
    {
        var beneficiario = await servico.ObterAsync(id, cancellationToken);

        return Ok(beneficiario);
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery(Name = "plano_id")] Guid? planoId,
        [FromQuery(Name = "status")] string? status = null,
        [FromQuery(Name = "pagina")] int pagina = 1,
        [FromQuery(Name = "tamanho")] int tamanho = 20,
        CancellationToken cancellationToken = default)
    {
        StatusBeneficiario? statusBeneficiario = null;

        if (!string.IsNullOrEmpty(status))
        {
            if (!Enum.TryParse<StatusBeneficiario>(status, out var parsed))
            {
                throw new ValidacaoException("Erro ao resolver status");
            }
            statusBeneficiario = parsed;
        }

        var (lista, total) = await servico.ListarAsync(planoId, statusBeneficiario, 
            pagina, tamanho, cancellationToken);

        var resposta = new PaginacaoResponse<BeneficiarioResponse>(
            lista.Select(BeneficiarioResponse.De).ToList(),
            pagina,
            tamanho,
            total);

        return Ok(resposta);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<BeneficiarioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] BeneficiarioRequest request,
        CancellationToken cancellationToken)
    {
        var dados = new BeneficiarioRequestDados(
            request.NomeCompleto, null, request.DataNascimento,
            request.PlanoId, request.Status);

        var beneficiario = await servico.AtualizarAsync(id, dados, cancellationToken);

        return Ok(BeneficiarioResponse.De(beneficiario));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErroResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deletar(Guid id, CancellationToken cancellationToken)
    {
        await servico.ExcluirAsync(id, cancellationToken);

        return NoContent();
    }
}
