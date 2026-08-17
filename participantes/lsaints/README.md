## 1. Resumo da entrega
- Corrigi os defeitos do Controller de beneficiario que impedia passar nos testes de unidade, e implementei os endpoints que faltavam
- Em Listar beneficiario adicionei páginação e parametros de consulta combináveis para filtro que são dinamicos (ou seja pode conter ou não um ou/e outros). 
- O CPF passou a validar os dígitos verificadores e rejeitar sequências, foi adicionado testes de validação de CPF, //("e a unicidade agora é garantida por índice único no banco, não por verificação
prévia"), 
- Separei a regra de negócio do controller de beneficiario para uma camada de serviço seguindo o padrão do controller de Planos. 
- No frontend terminei a parte de Beneficiários seguindo o padrão do bloco de Planos.
---

## 2. Decisões

### 2.1 Defeitos que encontrei no código base

**1. (controllers com regra de negócio)**

- **Onde:** `base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs`
- **O que estava errado:** O controller de Beneficiario tinha regras de negócio e persistência de dados na mesma camada ficando fora do padrão do projeto
- **Como percebi:** Li o arquivo BeneficiariosController.cs e comparei com `PlanosController.cs`
- **Como corrigi:** adicionando na camada de Serviço o arquivo `BeneficiariosController.cs` que centraliza a regra de negócio e persistência de dados
- **O que quebraria em produção:** Acredito que não quebraria em produção mas com certeza iria dificultar a manutenção no futuro quando a regra de negócio crescer

**2. (Testes falhando)**
- **Onde**: `base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs` e `base/backend-dotnet/tests/Desafio.Api.Tests/BeneficiariosTests.cs`
- **Como corrigi**: Lendo e rodadndo os testes de `BeneficiariosTests.cs` e ajustando os metodos de `BeneficiariosController.cs` para seguir o que teste descrevia e esperava 
- **O que quebraria em produção**: basicamente quebraria a regra de negócio do modulo de Beneficiario, pois simplesmente não existia fora dos testes e também quebraria na pipeline de CI/CD

**3. (Controller de beneficiario utilizava Objeto do Dominio e não DTO)**
- **Onde**: `base/backend-dotnet/src/Desafio.Api/Controllers/BeneficiariosController.cs`,
- **Como corrigi**: Criando os DTOs na camada de API em `base/backend-dotnet/src/Desafio.Api/Api/Contratos/BeneficiarioContratos.cs` para criar e responder o cliente e substitui o objeto de dominio no controller por esses novos DTOs
- **O que quebraria em produção**: Algum consumidor desavisado ou usuário com más intenções poderiam alterar dados que não deveria e o metodo do serviço não cobre a regra de negócio nesse ponto permitindo ter acesso á dados sensíveis

**4. (Os dados de Beneficiario não eram validados ao instanciar o objeto)**
- **Onde**: `base/backend-dotnet/src/Desafio.Api/Dominio/Beneficiario.cs`,
- **Como corrigi**: Criando construtores e metodos para validar entrada de alguns dados como no caso do CPF
- **O que quebraria em produção**: Além de que como a API está utilizando `EFCore` como ORM acaba exigindo um construtor vázio para funcionar a aplicação iria falhar o build, e também dados que precisariam ter uma validação mais complexa como o CPF iriam ser registrados e com certeza iria falhar ao integrar algum serviço que utiliza o CPF como campo tendo assim um dado inválido

### 2.2 Pontos em que a especificação não definiu o comportamento

> Para cada um: o que faltava, o que você decidiu e por quê.

**1. (o ponto em aberto)**

- **O que a spec não define:**
- **O que decidi:**
- **Por quê:**
- **O que eu consideraria se fosse decidir diferente:**

### 2.3 Inconsistências que percebi

> Divergências entre a especificação, os testes e o código existente. Diga qual caminho
> seguiu e por quê.

**1. (a inconsistência)**

- **A spec diz:**
- **O teste (ou o código) espera:**
- **Segui:**
- **Por quê:**

### 2.4 Decisões técnicas
- utilizei índice no campo de CPF com isUnique ao invés de validar apenas na regra de negócio além de garantir a imdepontecia agiliza a consulta por CPF.
- criei um DTO genérico para envelopar dados de listagens para facilitar quando adicionar mais módulos no futuro que precise de uma listagem padronizada
- Fiz uso dos Theory e InlineData no teste de validação de CPF para facilitar mais casos do mesmo teste
### 2.5 O que ficou de fora

> O que você não fez, e por quê. Falta de tempo é motivo válido e vale mais escrito do que
> omitido.

---

## 3. Uso de IA
**Nível de uso:** (nenhum / pontual / moderado / intenso)
pontual/moderado, algumas vezes utilizei para consulta apenas e para criar alguns metodos mais simples, mas teve algumas vezes que utilize para uma tarefa mais completa, como o caso de criar a camada de Serviço para Beneficiario e substiuir no controller


### 3.1 Ferramentas
- OpenCode
- ChatGPT

### 3.2 Os 3 prompts que mais influenciaram o resultado

> Transcreva cada um na íntegra. Para cada um: o que você aceitou, o que descartou e por quê.

**Prompt 1**

```
(cole o prompt aqui)
```

- **O que aceitei:**
- **O que descartei e por quê:**

**Prompt 2**

**Prompt 3**

### 3.3 O que fiz sem IA
Ajuste inicial no controller para que os testes de Beneficiario fossem realizados com sucesso

### 3.4 O que ainda não domino
Imdepotência, concorrência e Angular, são assuntos que aindam não consegui absorver com clareza, principalmente a Imdepotência, e ainda não tenho completo domínio sobre o Agular 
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

mas tambem teria uma regra no EFCore:

```
entidade.HasIndex(b => b.Cpf).IsUnique();
```

### 4.2 Um defeito que você corrigiu
**Escolha um dos defeitos que encontrou no código base e explique: por que o código original estava errado, e em que situação real ele quebraria em produção?**
O Controller de beneficiario utilizava o Objeto do Dominio e não DTO permitindo que algum consumidor desavisado ou usuário com más intenções poderiam alterar dados que não deveria e o metodo do serviço não cobre a regra de negócio nesse ponto permitindo ter acesso á dados sensíveis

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