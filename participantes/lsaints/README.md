## 1. Resumo da entrega
- Corrigi os defeitos do Controller de beneficiario que impedia passar nos testes de unidade, e implementei os endpoints que faltavam
- Em Listar beneficiario adicionei páginação e parametros de consulta combináveis para filtro que são dinamicos (ou seja pode conter ou não um ou/e outros). 
- O CPF passou a validar os dígitos verificadores e rejeitar sequências, foi adicionado testes de validação de CPF, //("e a unicidade agora é garantida por índice único no banco, não por verificação
prévia"), 
- Separei a regra de negócio do controller de beneficiario para uma camada de serviço seguindo o padrão do controller de Planos. 
- No frontend Adicionei listagem de Beneficiario seguindo a mesma estrutura do modulo de planos
- Adicionei ao nucleo/api uma interface para as respostas páginadas
- Adicionei o formulário para criação do beneficiario com validações
- Adicionei filtros para a listagem de beneficiarios
---

## 2. Decisões

### 2.1 Defeitos que encontrei no código base

**1. (controllers com regra de negócio)**

- **Onde:** `base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs`
- **O que estava errado:** O controller de Beneficiario tinha regras de negócio e persistência de dados na mesma camada ficando fora do padrão do projeto
- **Como percebi:** Li o arquivo BeneficiariosController.cs e comparei com `PlanosController.cs`
- **Como corrigi:** adicionando na camada de Serviço o arquivo `BeneficiariosController.cs` que centraliza a regra de negócio e persistência de dados
- **O que quebraria em produção:** Acredito que não quebraria em produção mas certamente iria dificultar a manutenção no futuro quando a regra de negócio crescer

**2. (Testes falhando)**
- **Onde**: `base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs` e `base/backend-dotnet/tests/Desafio.Api.Tests/BeneficiariosTests.cs`
- **Como corrigi**: Lendo e rodadndo os testes de `BeneficiariosTests.cs` e ajustando os metodos de `BeneficiariosController.cs` para seguir o que teste descrevia e esperava 
- **O que quebraria em produção**: basicamente quebraria a regra de negócio do modulo de Beneficiario, pois simplesmente não existia fora dos testes e também quebraria na pipeline de CI/CD

**3. (Controller de beneficiario utilizava Objeto do Dominio e não DTO)**
- **Onde**: `base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs`,
- **Como corrigi**: Criando os DTOs na camada de API em `base/backend-dotnet/src/Desafio.Api/Api/Contratos/BeneficiarioContratos.cs` para criar e responder o cliente e substitui o objeto de dominio no controller por esses novos DTOs
- **O que quebraria em produção**: O contrato da API ficaria diretamente acoplado à entidade de domínio. Além disso, utilizar a entidade diretamente como entrada pode permitir que propriedades que não deveriam ser alteradas naquele endpoint sejam vinculadas pelo model binding(o mecanismo que pega os dados que chegam na requisição HTTP e preenche automaticamente os parâmetros/objetos), dependendo da implementação

- **4. (Os dados de Beneficiario não eram validados ao instanciar o objeto)**
- **Onde**: `base/backend-dotnet/src/Desafio.Api/Dominio/Beneficiario.cs`,
- **Como corrigi**: Criando construtores e metodos para validar entrada de alguns dados como no caso do CPF
- **O que quebraria em produção**: Os dados que precisariam ter uma validação mais complexa como o CPF iriam ser registrados e acredito que iria falhar ao integrar algum serviço que utiliza o CPF como campo tendo assim um dado inválido

### 2.2 Pontos em que a especificação não definiu o comportamento

**1. (Ordenação na listagem de Beneficiario)**

- **O que a spec não define:** como deve ser ordenada a listagem
- **O que decidi:** ordenar por data `DataCadastro`
- **Por quê:** Pois assim temos mais previsibiliade do que estamos retornando para o cliente
- **O que eu consideraria se fosse decidir diferente:** ordenação poderia ser alterada para outro critério para manter a previsibilidade sem impactar o contrato da API

### 2.3 Inconsistências que percebi
**1. (Criar_ deve _devolver_ 201_ com_ header_ location)**
- **A spec diz:** POST 	/beneficiarios 	201 com header Location
- **O teste (ou o código) espera:** Criar_ deve _devolver_ 201_ com_ header_ location
- **Segui:** utilizei CreatedAtAction
- **Por quê:** pois ele já gera o location automaticamente e reutiliza uma Action já existente


**2.** (Atualizar beneficiario inativo deve retornar 409)
- **A spec diz:** Beneficiário com status INATIVO é um registro congelado: seus dados cadastrais não podem ser alterados, e uma tentativa de alteração responde 409
- **O teste**: Atualizar_dados_de_beneficiario_inativo_deve_devolver_200
- **Segui**: alterei o teste para que esperasse status code 409 e adicionei a regra no serviço: 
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
- **Por quê:** Para ficar de acordo com a especificação e garantir que só o status poderia ser atualizado como tambêm sujere a spec
 
### 2.4 Decisões técnicas
- utilizei índice no campo de CPF com isUnique ao invés de validar apenas na regra de negócio pois garante a unicidade do CPF em casos de concorrência
- criei um DTO genérico para envelopar dados de listagens para facilitar quando adicionar mais módulos no futuro que precise de uma listagem padronizada
- Fiz uso dos Theory e InlineData no teste de validação de CPF para facilitar mais casos do mesmo teste
### 2.5 O que ficou de fora

> O que você não fez, e por quê. Falta de tempo é motivo válido e vale mais escrito do que
> omitido.

---
Acredito que consegui concluir tudo a tempo

## 3. Uso de IA
**Nível de uso:** (nenhum / pontual / moderado / intenso)
pontual/moderado, Utilizei IA principalmente para consultas, criação de métodos mais simples e algumas tarefas mais completas, como a criação da camada de serviço de Beneficiário seguindo o padrão existente no projeto. Em todos os casos, revisei o resultado e fiz alterações quando a implementação gerada não estava de acordo com o padrão ou com as regras que eu estava planejando.


### 3.1 Ferramentas
- OpenCode
- ChatGPT

### 3.2 Os 3 prompts que mais influenciaram o resultado
**Prompt 1**

```
agora quero crie uma camada de Servico para desacoplar a regra de negocio e a persistencia de dados em @base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs siga o mesmo padrão de @base/backend-dotnet/src/Desafio.Api/Aplicacao/PlanoServico.cs 
```

- **O que aceitei:**using Desafio.Api.Dominio;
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
Aceitei o primeiro resultado gerado parcialmente pois não estava de acordo, faltava os metodos para verificar a unicidade dos dados
- **O que descartei e por quê:**
Nessa resposta em sí não descartei nada, pois o contexto foi limitado evitando alucinação mas como falei anteriormente faltava metodos para garantir a unicidade do CPF e evitar problemas em race condition
**Prompt 2**
```
agora crie uma response para Listar o Beneficiario com "dados": [ { "id": "...", "nome_completo": "...", "cpf": "...", "data_nascimento": "1990-05-12",
               "status": "ATIVO", "plano_id": "...", "data_cadastro": "2026-07-25T13:45:00Z" } ],
  "pagina": 1,
  "tamanho": 10,
  "total": 42 
```
- **O que aceitei:** namespace Desafio.Api.Api.Contratos;

public sealed record PaginatedResponse<T>(
    IReadOnlyList<T> Dados,
    int Pagina,
    int Tamanho,
    int Total); aceitei parcialmente o primeiro resultado, parcialmente pois não estava no padrão do projeto
- **O que descartei e por quê:**
Nessa resposta em sí não descartei mas modifiquei, ele entregou um código fora do padrão do projeto trazendo nomes de variáveis em inglês e depois pedi para que tornasse em um record genêrico
**Prompt 3**
```
implemente o metodo de DefinirDados de @base/backend-dotnet/src/Desafio.Api/Dominio/Beneficiario.cs base na estrutura e padrão de @base/backend-dotnet/src/Desafio.Api/Dominio/Plano.cs 
 File  base/backend-dotnet/src/Desafio.Api/Dominio/Beneficiario.cs 
 File  base/backend-dotnet/src/Desafio.Api/Dominio/Plano.cs 
```
- **O que aceitei:** public void DefinirDados(string? nomeCompleto, string? cpf, DateOnly? dataNascimento, Guid? planoId)
{
    nomeCompleto = nomeCompleto?.Trim() ?? string.Empty;

    var detalhes = new List<DetalheErro>();

    // nome_completo: obrigatório, 3-120 chars
    if (nomeCompleto.Length == 0)
        detalhes.Add(new DetalheErro("nome_completo", "obrigatorio"));
    else if (nomeCompleto.Length is < 3 or > 120)
        detalhes.Add(new DetalheErro("nome_completo", "tamanho_invalido"));

    // cpf: opcional (null = não altera), mas se fornecido deve ser válido
    if (cpf is not null)
    {
        cpf = cpf.Trim();
        if (cpf.Length == 0)
            detalhes.Add(new DetalheErro("cpf", "obrigatorio"));
        else if (!CpfEhValido(cpf))
            detalhes.Add(new DetalheErro("cpf", "invalido"));
        else if (!DigitosCpfVerificadoresEhValido(cpf))
            detalhes.Add(new DetalheErro("cpf", "digitos_nao_conferem"));
    }

    // data_nascimento: obrigatório
    if (!dataNascimento.HasValue)
        detalhes.Add(new DetalheErro("data_nascimento", "obrigatorio"));

    // plano_id: obrigatório
    if (!planoId.HasValue)
        detalhes.Add(new DetalheErro("plano_id", "obrigatorio"));

    if (detalhes.Count > 0)
        throw new ValidacaoException("Dados do beneficiário inválidos", detalhes);

    NomeCompleto = nomeCompleto;
    if (cpf is not null) Cpf = cpf;
    DataNascimento = dataNascimento!.Value;
    PlanoId = planoId!.Value;
} aceitei parcialmente o primeiro resultado, parcialmente pois não estava de acordo como eu estava planejando
- **O que descartei e por quê:**
Nessa resposta em sí não descartei mas modifiquei, ele entregou um código que continha um metodo para definir dados com CPF opcional, isso poderia abrir brecha para atualizar o CPF no endpoint de Atualização


### 3.3 O que fiz sem IA
- Fiz a análise inicial do Controller de Beneficiário e dos testes existentes.
- Identifiquei os problemas que estavam fazendo os testes falharem.
- Realizei os primeiros ajustes no Controller para que os testes de Beneficiário fossem executados com sucesso antes de utilizar IA para outras partes da implementação.

### 3.4 O que ainda não domino
Idempotência, concorrência e Angular são assuntos que ainda não domino completamente. Consigo compreender alguns conceitos e identificar onde eles podem ser importantes, porém ainda tenho dificuldade principalmente em aplicar idempotência e concorrência em cenários reais.
---

## 4. Perguntas de compreensão

### 4.1 Concorrência
Primeiramente o código iria validar se já existe alguem com aquele mesmo CPF:
```
var existe = await db.Beneficiarios.AnyAsync(b => b.Cpf == beneficiario.Cpf, cancellationToken);
        if (existe)
        {
            throw new ConflitoException("CPF já cadastrado");
        }
```

mas tambem teria essa configuração no EFCore:

```
entidade.HasIndex(b => b.Cpf).IsUnique();
```

### 4.2 Um defeito que você corrigiu
**Escolha um dos defeitos que encontrou no código base e explique: por que o código original estava errado, e em que situação real ele quebraria em produção?**
O Controller de Beneficiário utilizava diretamente o objeto de domínio ao invés de DTOs. Isso deixava o contrato da API acoplado à entidade de domínio e poderia permitir que propriedades que não deveriam ser alteradas naquele endpoint fossem recebidas pelo model binding.

Para corrigir, criei DTOs específicos na camada de API, definindo quais dados podem ser recebidos e retornados pelo cliente. Dessa forma, o domínio não fica diretamente exposto como contrato da API e consigo controlar melhor quais propriedades podem ser alteradas.

### 4.3 O trecho mais complexo

**Escolha o trecho mais complexo que a IA gerou para você, ou o trecho mais complexo do
projeto se você não usou IA, e explique linha a linha o que ele faz.**
```
private bool DigitosCpfVerificadoresEhValido(string? cpf)
    {
        var soma = 0;

        // Primeiro dígito verificador
        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);

        var resto = soma % 11;
        var primeiroDigito = resto < 2 ? 0 : 11 - resto;
	
	 // utilizando "- '0'" para converter o char numerico em    	    em inteiro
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
```