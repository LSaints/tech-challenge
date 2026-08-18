using Desafio.Api.Dominio;
using Desafio.Api.Infraestrutura;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Api.Aplicacao;

public class BeneficiarioServico(AppDbContext db)
{
    public async Task<(IReadOnlyList<Beneficiario> Lista, int Total)> ListarAsync(
        Guid? planoId,
        StatusBeneficiario? status,
        int pagina,
        int tamanho,
        CancellationToken cancellationToken)
    {
        var query = db.Beneficiarios.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status);
        }

        if (planoId.HasValue)
        {
            query = query.Where(b => b.PlanoId == planoId);
        }

        var lista = await query
            .OrderByDescending(b => b.DataCadastro)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync(cancellationToken);

        var total = await query.CountAsync(cancellationToken);

        foreach (var b in lista)
        {
            b.Plano = await db.Planos.FindAsync(b.PlanoId, cancellationToken);
        }

        return (lista, total);
    }

    public async Task<Beneficiario> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.Beneficiarios
            .FirstOrDefaultAsync(b => b.Id == id && b.Status == StatusBeneficiario.ATIVO, cancellationToken)
            ?? throw new NaoEncontradoException("Beneficiário não encontrado");
    }

    public async Task<Beneficiario> CriarAsync(BeneficiarioRequestDados dados, CancellationToken cancellationToken)
    {
        var beneficiario = new Beneficiario(
            dados.NomeCompleto, dados.Cpf, dados.DataNascimento,
            dados.PlanoId, dados.Status);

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
        await db.SaveChangesAsync(cancellationToken);

        return beneficiario;
    }

    public async Task<Beneficiario> AtualizarAsync(Guid id, BeneficiarioRequestDados dados, CancellationToken cancellationToken)
    {
        var beneficiario = await db.Beneficiarios
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken)
            ?? throw new NaoEncontradoException("Beneficiário não encontrado");

        var planoExistente = await db.Planos.AnyAsync(p => p.Id == dados.PlanoId, cancellationToken);
        if (!planoExistente)
        {
            throw new NaoProcessavelException("Plano informado não existe");
        }

        beneficiario.DefinirDados(dados.NomeCompleto, dados.DataNascimento, dados.PlanoId, dados.Status);
        await db.SaveChangesAsync(cancellationToken);

        return beneficiario;
    }

    public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var beneficiario = await db.Beneficiarios
            .FirstOrDefaultAsync(b => b.Id == id && b.Status == StatusBeneficiario.ATIVO, cancellationToken)
            ?? throw new NaoEncontradoException("Beneficiário não encontrado");

        beneficiario.Status = StatusBeneficiario.INATIVO;
        await db.SaveChangesAsync(cancellationToken);
    }
}

public sealed record BeneficiarioRequestDados(
    string? NomeCompleto,
    string? Cpf,
    DateOnly? DataNascimento,
    Guid PlanoId,
    StatusBeneficiario Status);
