using Desafio.Api.Dominio;

namespace Desafio.Api.Api.Contratos;

public sealed record CriarBeneficiarioRequest(string? NomeCompleto, string? Cpf, DateOnly? DataNascimento, Guid PlanoId, StatusBeneficiario Status);

public sealed record BeneficiarioRequest(string? NomeCompleto, DateOnly? DataNascimento, Guid PlanoId, StatusBeneficiario Status);

public sealed record BeneficiarioResponse(Guid Id, string NomeCompleto, DateOnly DataNascimento, Guid PlanoId, string Status)
{
    public static BeneficiarioResponse De(Beneficiario beneficiario) =>
        new(beneficiario.Id, beneficiario.NomeCompleto, beneficiario.DataNascimento, beneficiario.PlanoId, beneficiario.Status.ToString());
}