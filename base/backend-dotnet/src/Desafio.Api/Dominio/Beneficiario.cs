namespace Desafio.Api.Dominio;

public enum StatusBeneficiario
{
    ATIVO,
    INATIVO
}

public class Beneficiario
{
    private Beneficiario()
    {
    }

    public Beneficiario(string? nomeCompleto, string? cpf, DateOnly? dataNascimento, Guid? planoId, StatusBeneficiario? status)
        : this(Guid.NewGuid(), nomeCompleto, cpf, dataNascimento, planoId, status)
    {
    }

    public Beneficiario(Guid id, string? nomeCompleto, string? cpf, DateOnly? dataNascimento, Guid? planoId, StatusBeneficiario? status)
    {
        Id = id;
        DataCadastro = DateTime.UtcNow;
        DefinirDadosComCpf(nomeCompleto, cpf, dataNascimento, planoId, status);
    }

    public Guid Id { get; set; }

    public string NomeCompleto { get; set; } = null!;

    public string Cpf { get; set; } = null!;

    public DateOnly DataNascimento { get; set; }

    public StatusBeneficiario Status { get; set; }

    public Guid PlanoId { get; set; }

    public Plano? Plano { get; set; }

    public DateTime DataCadastro { get; set; }

    public void DefinirDadosComCpf(string? nomeCompleto, string? cpf, DateOnly? dataNascimento,
        Guid? planoId, StatusBeneficiario? status)
    {
        cpf = cpf?.Trim() ?? string.Empty;

        var detalhes = new List<DetalheErro>();

        if (cpf.Length == 0)
        {
            detalhes.Add(new DetalheErro("cpf", "obrigatorio"));
        }
        else if (!CpfEhValido(cpf))
        {
            detalhes.Add(new DetalheErro("cpf", "invalido"));
        }
        else if (!DigitosCpfVerificadoresEhValido(cpf))
        {
            detalhes.Add(new DetalheErro("cpf", "digitos_nao_conferem"));
        }

        if (detalhes.Count > 0)
        {
            throw new ValidacaoException("Dados do beneficiário inválidos", detalhes);
        }

        Cpf = cpf;
        DefinirDados(nomeCompleto, dataNascimento, planoId, status);
    }

    public void DefinirDados(string? nomeCompleto, DateOnly? dataNascimento, Guid? planoId, StatusBeneficiario? status)
    {
        nomeCompleto = nomeCompleto?.Trim() ?? string.Empty;

        var detalhes = new List<DetalheErro>();

        if (nomeCompleto.Length == 0)
        {
            detalhes.Add(new DetalheErro("nome_completo", "obrigatorio"));
        }
        else if (nomeCompleto.Length is < 3 or > 120)
        {
            detalhes.Add(new DetalheErro("nome_completo", "tamanho_invalido"));
        }

        if (!dataNascimento.HasValue)
        {
            detalhes.Add(new DetalheErro("data_nascimento", "obrigatorio"));
        }

        if (!planoId.HasValue)
        {
            detalhes.Add(new DetalheErro("plano_id", "obrigatorio"));
        }

        if (!status.HasValue)
        {
            detalhes.Add(new DetalheErro("status", "obrigatorio"));
        }

        if (detalhes.Count > 0)
        {
            throw new ValidacaoException("Dados do beneficiário inválidos", detalhes);
        }

        NomeCompleto = nomeCompleto;
        DataNascimento = dataNascimento!.Value;
        PlanoId = planoId!.Value;
        Status = status!.Value;
    }

    private bool CpfEhValido(string? cpf)
    {

        if (string.IsNullOrEmpty(cpf))
        {
            return false;
        }
        
        cpf = new string(cpf.Where(char.IsDigit).ToArray());
        
        if (cpf.Length != 11)
        
        {
            return false;
        }

        if (cpf.Distinct().Count() == 1)
        {
            return false;
        }
        
        return true;
    }

    private bool DigitosCpfVerificadoresEhValido(string? cpf)
    {
        var soma = 0;

        // Primeiro dígito verificador
        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);

        var resto = soma % 11;
        var primeiroDigito = resto < 2 ? 0 : 11 - resto;

        if (primeiroDigito != cpf[9] - '0')
        {
            return false;
            
        }

        soma = 0;

        for (int i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * (11 - i);

        resto = soma % 11;
        var segundoDigito = resto < 2 ? 0 : 11 - resto;

        return segundoDigito == cpf[10] - '0';
    }
}
