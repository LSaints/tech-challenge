using Desafio.Api.Dominio;
using Desafio.Api.Infraestrutura;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Desafio.Api.Aplicacao;

public class BeneficiarioServico(AppDbContext db)
{
    private const string CodigoViolacaoDeUnicidade = "23505";
    
    public async Task<(IReadOnlyList<Beneficiario> Lista, int Total)> ListarAsync(
        Guid? planoId,
        StatusBeneficiario? status,
        int pagina,
        int tamanho,
        CancellationToken cancellationToken)
    {
        
        if (pagina < 1)
        {
            throw new ValidacaoException("Página inválida");
        }

        if (tamanho is < 1 or > 100)
        {
            throw new ValidacaoException("Tamanho da página fora do aceitável");
        }
        
        var query = db.Beneficiarios
            .Where(b => b.DataExclusao == null);
        
        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status);
        }

        if (planoId.HasValue)
        {
            query = query.Where(b => b.PlanoId == planoId);
        }

        var lista = await query
            .Include(b => b.Plano)
            .OrderByDescending(b => b.DataCadastro)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync(cancellationToken);

        var total = await query.CountAsync(cancellationToken);

        return (lista, total);
    }

    public async Task<Beneficiario> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.Beneficiarios
                .FirstOrDefaultAsync(
                    b => b.Id == id &&
                         b.DataExclusao == null,
                    cancellationToken)
            ?? throw new NaoEncontradoException(
                "Beneficiário não encontrado");
    }

    public async Task<Beneficiario> CriarAsync(BeneficiarioRequestDados dados, CancellationToken cancellationToken)
    {
        var beneficiario = new Beneficiario(
            dados.NomeCompleto, dados.Cpf, dados.DataNascimento,
            dados.PlanoId, StatusBeneficiario.ATIVO);

        var planoExiste = await db.Planos.AnyAsync(p => p.Id == beneficiario.PlanoId, cancellationToken);
        if (!planoExiste)
        {
            throw new NaoProcessavelException("Plano informado não existe");
        }

        var existe = await db.Beneficiarios.AnyAsync(b => b.Cpf == beneficiario.Cpf, cancellationToken);
        if (existe)
        {
            throw new ConflitoException("CPF já cadastrado");
        }

        db.Beneficiarios.Add(beneficiario);
        await SalvarAsync(cancellationToken);

        return beneficiario;
    }

    public async Task<Beneficiario> AtualizarAsync(Guid id, BeneficiarioRequestDados dados, CancellationToken cancellationToken)
    {
        var beneficiario = await ObterAsync(id, cancellationToken);

        if (beneficiario.Status == StatusBeneficiario.INATIVO)
        {
            if (dados.Status != StatusBeneficiario.ATIVO)
            {
                throw new ConflitoException(
                    "Beneficiário inativo só pode ser reativado");
            }

            beneficiario.Status = StatusBeneficiario.ATIVO;

            await SalvarAsync(cancellationToken);

            return beneficiario;
        }
        
        var planoExistente = await db.Planos.AnyAsync(p => p.Id == dados.PlanoId, cancellationToken);
        if (!planoExistente)
        {
            throw new NaoProcessavelException("Plano informado não existe");
        }

        beneficiario.DefinirDados(dados.NomeCompleto, dados.Cpf, dados.DataNascimento, dados.PlanoId, dados.Status);
        await SalvarAsync(cancellationToken);

        return beneficiario;
    }

    public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var beneficiario = await db.Beneficiarios
                               .FirstOrDefaultAsync(b => b.Id == id && b.DataExclusao == null, cancellationToken) 
                           ?? throw new NaoEncontradoException("Beneficiário não encontrado");

        beneficiario.Excluir();

        await SalvarAsync(cancellationToken);
    }
    
    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException excecao) when (EhViolacaoDeUnicidade(excecao))
        {
            throw new ConflitoException("Já existe beneficiario cadastrado com esse CPF");
        }
    }
    
    private static bool EhViolacaoDeUnicidade(DbUpdateException excecao) =>
        excecao.InnerException is PostgresException postgres &&
        postgres.SqlState == CodigoViolacaoDeUnicidade;
}

public sealed record BeneficiarioRequestDados(
    string? NomeCompleto,
    string? Cpf,
    DateOnly? DataNascimento,
    Guid PlanoId,
    StatusBeneficiario? Status);
