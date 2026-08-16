using Desafio.Api.Api.Contratos;
using Desafio.Api.Dominio;
using Desafio.Api.Infraestrutura;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Api.Controllers;

[ApiController]
[Route("beneficiarios")]
[Produces("application/json")]
public class BeneficiariosController : ControllerBase
{
    private readonly AppDbContext _db;

    public BeneficiariosController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] Beneficiario beneficiario)
    {
        if (beneficiario.Cpf.Length == 11)
        {
            // Mesmo modelo do PlanoServico: a garantia de unicidade é o índice único da
            // tabela, e esta consulta prévia existe só para recusar o pedido antes de ele
            // chegar no banco.
            
            var planoExiste =  await _db.Planos.AnyAsync(p => p.Id == beneficiario.PlanoId);
            if (!planoExiste)
            {
                return UnprocessableEntity();
            }
            
            var existe = _db.Beneficiarios.Any(b => b.Cpf == beneficiario.Cpf);
            
            if (!existe)
            {
                _db.Beneficiarios.Add(beneficiario);
                await _db.SaveChangesAsync();
                return CreatedAtAction(nameof(Obter), new { id = beneficiario.Id }, beneficiario);
                // utilizei CreatedAtAction pois ele gera o location automaticamente a partir de uma action existente
            }

            return Conflict("CPF ja cadastrado");
        }

        return BadRequest("CPF invalido");
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken cancellationToken)
    {
        var beneficiario = await _db.Beneficiarios
            .FirstOrDefaultAsync(b => b.Id == id && b.Status == StatusBeneficiario.ATIVO, cancellationToken);
        if (beneficiario is null) 
        {
            return NotFound();
        }
        return Ok(beneficiario);
    }

    
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery(Name = "plano_id")] Guid? planoId,
        [FromQuery(Name = "status")] string? status = "ATIVO",
        [FromQuery(Name = "pagina")] int pagina = 1,
        [FromQuery(Name = "tamanho")] int tamanho = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Beneficiarios.AsQueryable();
        if (!string.IsNullOrEmpty(status))
        {
            var statusParseado = Enum.TryParse<StatusBeneficiario>(status, out var statusBeneficiario);
            if (!statusParseado)
            {
                return BadRequest();
            }
            
            query = query.Where(b => b.Status == statusBeneficiario);
        }

        if (planoId.HasValue)
        {
            query = query.Where(b => b.PlanoId == planoId);
        }
        
        
        var lista = await query
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync(cancellationToken);

        var total = await query.CountAsync();
        
        // O plano é resolvido aqui, e não na consulta principal, porque o FindAsync usa o
        // cache do contexto: a listagem continua fazendo uma única ida ao banco, qualquer
        // que seja o tamanho da página.
        foreach (var b in lista)
        {
            b.Plano = await _db.Planos.FindAsync(b.PlanoId, cancellationToken);
        }

        return Ok(new
        {
            total,
            pagina,
            tamanho,
            dados = lista
        });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] BeneficiarioRequest request,
        CancellationToken cancellationToken)
    {
        var beneficiario = await _db.Beneficiarios
            .FirstOrDefaultAsync(
                b => b.Id == id,
                cancellationToken);

        if (beneficiario is null)
            return NotFound();
        
        var planoExistente = await _db.Planos.AnyAsync(p => p.Id == request.PlanoId, cancellationToken);
        if (!planoExistente)
            return UnprocessableEntity();

        beneficiario.NomeCompleto = request.NomeCompleto;
        beneficiario.DataNascimento = (DateOnly)request.DataNascimento!;
        beneficiario.PlanoId = request.PlanoId;
        beneficiario.Status = request.Status;

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(BeneficiarioResponse.De(beneficiario));
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deletar(Guid id, CancellationToken cancellationToken)
    {
        var beneficiarioExistente = await _db.Beneficiarios
            .FirstOrDefaultAsync(b => b.Id == id && b.Status == StatusBeneficiario.ATIVO, cancellationToken);
        if (beneficiarioExistente is null)
        {
            return NotFound();
        }

        beneficiarioExistente.Status = StatusBeneficiario.INATIVO;
        _db.Beneficiarios.Update(beneficiarioExistente);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
