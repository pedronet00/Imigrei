using Imigrei.Domain.Enums;
using Imigrei.Domain.Exceptions;
using Imigrei.Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace Imigrei.Domain.Entities.Imigrantes;

public class Imigrante
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public DateTime DataNascimento { get; private set; }

    public EstadoCivilEnum EstadoCivil { get; private set; }

    public string CidadeOrigem { get; private set; } = string.Empty;

    public string PaisOrigem { get; private set; } = string.Empty;

    public string IdiomaPrincipal { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string OcupacaoPrincipal { get; private set; } = string.Empty;

    public StatusEmissaoCPFEnum StatusEmissaoCPF { get; private set; }

    public string? Cpf { get; private set; }

    public string NomeMae { get; private set; } = string.Empty;

    public string NomePai { get; private set; } = string.Empty;

    public bool TaxaRnm { get; private set; }

    public DocumentoViagemEnum DocumentoViagem { get; private set; }

    public string PaisEmissorDocumentoViagem { get; private set; } = string.Empty;

    public string NumeroDocumentoViagem { get; private set; } = string.Empty;

    public DateTime DataEntradaBrasil { get; private set; }

    public MeioEntradaBrasilEnum MeioEntradaBrasil { get; private set; }

    public string CidadeEntradaBrasil { get; private set; } = string.Empty;

    public string UfEntradaBrasil { get; private set; } = string.Empty;

    public string? Cep { get; private set; }

    public string? Logradouro { get; private set; }

    public int? Numero { get; private set; }

    public string? Complemento { get; private set; }

    public string? Bairro { get; private set; }

    public string? Cidade { get; private set; }

    public string? Uf { get; private set; }

    public string? CepTrabalho { get; private set; }

    public string? LogradouroTrabalho { get; private set; }

    public int? NumeroTrabalho { get; private set; }

    public string? ComplementoTrabalho { get; private set; }

    public string? BairroTrabalho { get; private set; }

    public string? CidadeTrabalho { get; private set; }

    public string? UfTrabalho { get; private set; }

    public string Telefone { get; private set; } = string.Empty;

    /// <summary>
    /// Momento em que o imigrante entrou no sistema. Definida uma única vez, na
    /// criação — editar o cadastro não a altera.
    /// </summary>
    public DateTime DataCadastro { get; private set; }

    private readonly List<ImigranteArquivo> _arquivos = new();
    public IReadOnlyCollection<ImigranteArquivo> Arquivos => _arquivos.AsReadOnly();

    private readonly List<ImigranteAcoes> _acoes = new();
    public IReadOnlyCollection<ImigranteAcoes> Acoes => _acoes.AsReadOnly();

    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private static readonly Regex CepRegex =
        new(@"^\d{5}-?\d{3}$", RegexOptions.Compiled);

    private static readonly string[] UfsValidas =
    {
        "AC","AL","AP","AM","BA","CE","DF","ES","GO","MA","MT","MS","MG",
        "PA","PB","PR","PE","PI","RJ","RN","RS","RO","RR","SC","SP","SE","TO"
    };

    protected Imigrante() { }

    public Imigrante(
        string nome,
        DateTime dataNascimento,
        EstadoCivilEnum estadoCivil,
        string cidadeOrigem,
        string paisOrigem,
        string idiomaPrincipal,
        string email,
        string ocupacaoPrincipal,
        StatusEmissaoCPFEnum statusEmissaoCPF,
        string? cpf,
        string nomeMae,
        string nomePai,
        bool taxaRnm,
        DocumentoViagemEnum documentoViagem,
        string paisEmissorDocumentoViagem,
        string numeroDocumentoViagem,
        DateTime dataEntradaBrasil,
        MeioEntradaBrasilEnum meioEntradaBrasil,
        string cidadeEntradaBrasil,
        string ufEntradaBrasil,
        string? cep,
        string? logradouro,
        int? numero,
        string? complemento,
        string? bairro,
        string? cidade,
        string? uf,
        string? cepTrabalho,
        string? logradouroTrabalho,
        int? numeroTrabalho,
        string? complementoTrabalho,
        string? bairroTrabalho,
        string? cidadeTrabalho,
        string? ufTrabalho,
        string telefone)
    {
        DefinirDados(
            nome, dataNascimento, estadoCivil, cidadeOrigem, paisOrigem, idiomaPrincipal,
            email, ocupacaoPrincipal, statusEmissaoCPF, cpf, nomeMae, nomePai, taxaRnm,
            documentoViagem, paisEmissorDocumentoViagem, numeroDocumentoViagem,
            dataEntradaBrasil, meioEntradaBrasil, cidadeEntradaBrasil, ufEntradaBrasil,
            cep, logradouro, numero, complemento, bairro, cidade, uf,
            cepTrabalho, logradouroTrabalho, numeroTrabalho, complementoTrabalho,
            bairroTrabalho, cidadeTrabalho, ufTrabalho, telefone);

        DataCadastro = DateTime.UtcNow;

        Validate();

        Id = Guid.NewGuid();
    }

    /// <summary>
    /// Aplica um novo conjunto de dados à instância existente, revalidando tudo.
    /// Editar é mutar o próprio agregado — criar outra instância com o mesmo Id
    /// quebraria o rastreamento do ORM e perderia a identidade.
    /// </summary>
    public void Atualizar(
        string nome,
        DateTime dataNascimento,
        EstadoCivilEnum estadoCivil,
        string cidadeOrigem,
        string paisOrigem,
        string idiomaPrincipal,
        string email,
        string ocupacaoPrincipal,
        StatusEmissaoCPFEnum statusEmissaoCPF,
        string? cpf,
        string nomeMae,
        string nomePai,
        bool taxaRnm,
        DocumentoViagemEnum documentoViagem,
        string paisEmissorDocumentoViagem,
        string numeroDocumentoViagem,
        DateTime dataEntradaBrasil,
        MeioEntradaBrasilEnum meioEntradaBrasil,
        string cidadeEntradaBrasil,
        string ufEntradaBrasil,
        string? cep,
        string? logradouro,
        int? numero,
        string? complemento,
        string? bairro,
        string? cidade,
        string? uf,
        string? cepTrabalho,
        string? logradouroTrabalho,
        int? numeroTrabalho,
        string? complementoTrabalho,
        string? bairroTrabalho,
        string? cidadeTrabalho,
        string? ufTrabalho,
        string telefone)
    {
        DefinirDados(
            nome, dataNascimento, estadoCivil, cidadeOrigem, paisOrigem, idiomaPrincipal,
            email, ocupacaoPrincipal, statusEmissaoCPF, cpf, nomeMae, nomePai, taxaRnm,
            documentoViagem, paisEmissorDocumentoViagem, numeroDocumentoViagem,
            dataEntradaBrasil, meioEntradaBrasil, cidadeEntradaBrasil, ufEntradaBrasil,
            cep, logradouro, numero, complemento, bairro, cidade, uf,
            cepTrabalho, logradouroTrabalho, numeroTrabalho, complementoTrabalho,
            bairroTrabalho, cidadeTrabalho, ufTrabalho, telefone);

        Validate();
    }

    private void DefinirDados(
        string nome,
        DateTime dataNascimento,
        EstadoCivilEnum estadoCivil,
        string cidadeOrigem,
        string paisOrigem,
        string idiomaPrincipal,
        string email,
        string ocupacaoPrincipal,
        StatusEmissaoCPFEnum statusEmissaoCPF,
        string? cpf,
        string nomeMae,
        string nomePai,
        bool taxaRnm,
        DocumentoViagemEnum documentoViagem,
        string paisEmissorDocumentoViagem,
        string numeroDocumentoViagem,
        DateTime dataEntradaBrasil,
        MeioEntradaBrasilEnum meioEntradaBrasil,
        string cidadeEntradaBrasil,
        string ufEntradaBrasil,
        string? cep,
        string? logradouro,
        int? numero,
        string? complemento,
        string? bairro,
        string? cidade,
        string? uf,
        string? cepTrabalho,
        string? logradouroTrabalho,
        int? numeroTrabalho,
        string? complementoTrabalho,
        string? bairroTrabalho,
        string? cidadeTrabalho,
        string? ufTrabalho,
        string telefone)
    {
        Nome = nome;
        DataNascimento = dataNascimento;
        EstadoCivil = estadoCivil;
        CidadeOrigem = cidadeOrigem;
        PaisOrigem = paisOrigem;
        IdiomaPrincipal = idiomaPrincipal;
        Email = email;
        OcupacaoPrincipal = ocupacaoPrincipal;
        StatusEmissaoCPF = statusEmissaoCPF;
        Cpf = SomenteDigitos(cpf);
        NomeMae = nomeMae;
        NomePai = nomePai;
        TaxaRnm = taxaRnm;
        DocumentoViagem = documentoViagem;
        PaisEmissorDocumentoViagem = paisEmissorDocumentoViagem;
        NumeroDocumentoViagem = numeroDocumentoViagem;
        DataEntradaBrasil = dataEntradaBrasil;
        MeioEntradaBrasil = meioEntradaBrasil;
        CidadeEntradaBrasil = cidadeEntradaBrasil;
        UfEntradaBrasil = ufEntradaBrasil;
        Cep = Opcional(cep);
        Logradouro = Opcional(logradouro);
        // Formulários costumam mandar 0 quando o campo fica em branco.
        Numero = numero == 0 ? null : numero;
        Complemento = Opcional(complemento);
        Bairro = Opcional(bairro);
        Cidade = Opcional(cidade);
        Uf = Opcional(uf)?.ToUpperInvariant();
        CepTrabalho = Opcional(cepTrabalho);
        LogradouroTrabalho = Opcional(logradouroTrabalho);
        NumeroTrabalho = numeroTrabalho == 0 ? null : numeroTrabalho;
        ComplementoTrabalho = Opcional(complementoTrabalho);
        BairroTrabalho = Opcional(bairroTrabalho);
        CidadeTrabalho = Opcional(cidadeTrabalho);
        UfTrabalho = Opcional(ufTrabalho)?.ToUpperInvariant();
        Telefone = telefone;
    }


    /// <summary>
    /// Valida todo o estado da entidade. Lança DomainException na primeira
    /// regra violada, listando o campo correspondente.
    /// </summary>
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Nome))
            throw new DomainException("Nome não pode ser vazio.");

        // O JSON aceita qualquer inteiro num enum; sem isso, valores fora da lista
        // iam para o banco como "4", "5"...
        if (!Enum.IsDefined(EstadoCivil))
            throw new DomainException("Estado civil inválido.");

        if (!Enum.IsDefined(MeioEntradaBrasil))
            throw new DomainException("Meio de entrada no Brasil inválido.");

        if (!Enum.IsDefined(DocumentoViagem))
            throw new DomainException("Tipo de documento de viagem inválido.");

        if (!Enum.IsDefined(StatusEmissaoCPF))
            throw new DomainException("Status de emissão do CPF inválido.");

        if (Nome.Length > 200)
            throw new DomainException("Nome não pode ter mais que 200 caracteres.");

        if (DataNascimento == default)
            throw new DomainException("Data de nascimento é obrigatória.");

        if (DataNascimento > DateTime.UtcNow)
            throw new DomainException("Data de nascimento não pode ser no futuro.");

        if (DataNascimento < DateTime.UtcNow.AddYears(-130))
            throw new DomainException("Data de nascimento inválida.");

        if (string.IsNullOrWhiteSpace(CidadeOrigem))
            throw new DomainException("Cidade de origem não pode ser vazia.");

        if (string.IsNullOrWhiteSpace(PaisOrigem))
            throw new DomainException("País de origem não pode ser vazio.");

        if (string.IsNullOrWhiteSpace(IdiomaPrincipal))
            throw new DomainException("Idioma principal não pode ser vazio.");

        if (string.IsNullOrWhiteSpace(Email))
            throw new DomainException("E-mail é obrigatório.");

        if (!EmailRegex.IsMatch(Email))
            throw new DomainException("E-mail em formato inválido.");

        if (string.IsNullOrWhiteSpace(OcupacaoPrincipal))
            throw new DomainException("Ocupação principal não pode ser vazia.");

        if (StatusEmissaoCPF == StatusEmissaoCPFEnum.Concluido && Cpf is null)
            throw new DomainException("CPF é obrigatório quando o status de emissão é concluído.");

        if (string.IsNullOrWhiteSpace(NomeMae))
            throw new DomainException("Nome da mãe não pode ser vazio.");

        if (string.IsNullOrWhiteSpace(NomePai))
            throw new DomainException("Nome do pai não pode ser vazio.");

        if (string.IsNullOrWhiteSpace(PaisEmissorDocumentoViagem))
            throw new DomainException("País emissor do documento de viagem não pode ser vazio.");

        if (string.IsNullOrWhiteSpace(NumeroDocumentoViagem))
            throw new DomainException("Número do documento de viagem não pode ser vazio.");

        if (DataEntradaBrasil == default)
            throw new DomainException("Data de entrada no Brasil é obrigatória.");

        if (DataEntradaBrasil > DateTime.UtcNow)
            throw new DomainException("Data de entrada no Brasil não pode ser no futuro.");

        if (DataEntradaBrasil < DataNascimento)
            throw new DomainException("Data de entrada no Brasil não pode ser anterior à data de nascimento.");

        if (string.IsNullOrWhiteSpace(CidadeEntradaBrasil))
            throw new DomainException("Cidade de entrada no Brasil não pode ser vazia.");

        if (string.IsNullOrWhiteSpace(UfEntradaBrasil) || !UfsValidas.Contains(UfEntradaBrasil.ToUpperInvariant()))
            throw new DomainException("UF de entrada no Brasil é inválida.");

        // Endereço residencial é opcional: cada campo só é validado se informado.
        if (Cep is not null && !CepRegex.IsMatch(Cep))
            throw new DomainException("CEP residencial está em formato inválido. Use 00000-000.");

        if (Numero is < 0)
            throw new DomainException("Número do endereço não pode ser negativo.");

        if (Uf is not null && !UfsValidas.Contains(Uf))
            throw new DomainException("UF residencial é inválida.");

        // Endereço de trabalho também é opcional (nem todo imigrante está empregado).
        if (CepTrabalho is not null && !CepRegex.IsMatch(CepTrabalho))
            throw new DomainException("CEP do trabalho está em formato inválido. Use 00000-000.");

        if (NumeroTrabalho is < 0)
            throw new DomainException("Número do endereço de trabalho não pode ser negativo.");

        if (UfTrabalho is not null && !UfsValidas.Contains(UfTrabalho))
            throw new DomainException("UF do trabalho é inválida.");

        var digitosTelefone = new string(Telefone?.Where(char.IsDigit).ToArray() ?? Array.Empty<char>());
        if (digitosTelefone.Length < 10 || digitosTelefone.Length > 11)
            throw new DomainException("Telefone deve conter DDD + número (10 ou 11 dígitos).");

        // Limites das colunas no banco: estourá-los vira erro 500 sem explicação.
        ValidarTamanho(Email, 150, "E-mail");
        ValidarTamanho(CidadeOrigem, 100, "Cidade de origem");
        ValidarTamanho(PaisOrigem, 100, "País de origem");
        ValidarTamanho(IdiomaPrincipal, 50, "Idioma principal");
        ValidarTamanho(OcupacaoPrincipal, 150, "Ocupação principal");
        ValidarTamanho(NomeMae, 200, "Nome da mãe");
        ValidarTamanho(NomePai, 200, "Nome do pai");
        ValidarTamanho(Telefone, 20, "Telefone");
        ValidarTamanho(PaisEmissorDocumentoViagem, 100, "País emissor do documento de viagem");
        ValidarTamanho(NumeroDocumentoViagem, 50, "Número do documento de viagem");
        ValidarTamanho(CidadeEntradaBrasil, 100, "Cidade de entrada no Brasil");
        ValidarTamanho(Logradouro, 200, "Rua");
        ValidarTamanho(Complemento, 100, "Complemento");
        ValidarTamanho(Bairro, 100, "Bairro");
        ValidarTamanho(Cidade, 100, "Cidade");
        ValidarTamanho(LogradouroTrabalho, 200, "Rua do trabalho");
        ValidarTamanho(ComplementoTrabalho, 100, "Complemento do trabalho");
        ValidarTamanho(BairroTrabalho, 100, "Bairro do trabalho");
        ValidarTamanho(CidadeTrabalho, 100, "Cidade do trabalho");

        // Cpf já chega só com dígitos (máscara removida em DefinirDados).
        if (Cpf is not null && Cpf.Length != 11)
            throw new DomainException("CPF deve conter 11 dígitos.");
    }

    /// <summary>Remove máscara (pontos, traço). Sem nenhum dígito conta como não informado.</summary>
    private static string? SomenteDigitos(string? valor)
    {
        var digitos = new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());
        return digitos.Length == 0 ? null : digitos;
    }

    private static void ValidarTamanho(string? valor, int maximo, string campo)
    {
        if (valor is not null && valor.Length > maximo)
            throw new DomainException($"{campo} não pode ter mais que {maximo} caracteres.");
    }

    /// <summary>Texto em branco conta como não informado.</summary>
    private static string? Opcional(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}