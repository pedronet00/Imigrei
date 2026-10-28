using Imigrei.Application.Interfaces;
using Imigrei.Domain.Entities.Imigrantes;
using Imigrei.Domain.Enums;
using Imigrei.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;

namespace Imigrei.Infrastructure.Data.Seed;

/// <summary>
/// Popula o banco com imigrantes fictícios, histórico de ações e documentos,
/// para demonstração. Só roda com o banco vazio de imigrantes e só quando
/// <c>Seed:Imigrantes=true</c> — nunca entra sozinho em produção.
/// </summary>
/// <remarks>
/// O gerador usa semente fixa: rodar de novo num banco limpo produz os mesmos
/// nomes. As datas são relativas a "agora", espalhadas pelos últimos 12 meses
/// para que dashboard e relatórios tenham série histórica.
/// </remarks>
public static class ImigranteDataSeeder
{
    private const int QuantidadeImigrantes = 60;

    private sealed record PerfilPais(
        string Pais,
        string Idioma,
        double Peso,
        MeioEntradaBrasilEnum MeioEntrada,
        string CidadeEntrada,
        string UfEntrada,
        string PrefixoDocumento,
        string[] Cidades,
        string[] NomesMasculinos,
        string[] NomesFemininos,
        string[] Sobrenomes);

    private sealed record Destino(
        string Cidade, string Uf, string PrefixoCep, string Ddd, string[] Bairros);

    private static readonly PerfilPais[] Paises =
    [
        new("Venezuela", "Espanhol", 5, MeioEntradaBrasilEnum.Terrestre, "Pacaraima", "RR", "V",
            ["Caracas", "Maracaibo", "Valencia", "Barquisimeto", "Puerto Ordaz"],
            ["Carlos", "José", "Luis", "Andrés", "Miguel", "Jesús"],
            ["María", "Daniela", "Andreína", "Yusmary", "Gabriela", "Valentina"],
            ["González", "Rodríguez", "Pérez", "Hernández", "Medina", "Rojas", "Castillo"]),
        new("Haiti", "Crioulo haitiano", 3, MeioEntradaBrasilEnum.Aerea, "Guarulhos", "SP", "HT",
            ["Porto Príncipe", "Cap-Haïtien", "Gonaïves", "Les Cayes"],
            ["Jean", "Peterson", "Wesley", "Frantz", "Rodney"],
            ["Marie", "Nadège", "Roseline", "Fabiola", "Mirlande"],
            ["Pierre", "Joseph", "Charles", "Louis", "Dorvil", "Saint-Fleur"]),
        new("Bolívia", "Espanhol", 2, MeioEntradaBrasilEnum.Terrestre, "Corumbá", "MS", "BO",
            ["La Paz", "Cochabamba", "Santa Cruz de la Sierra", "El Alto"],
            ["Juan", "Freddy", "Marco", "Wilson", "Rodrigo"],
            ["Ximena", "Rosa", "Lucía", "Paola", "Wara"],
            ["Mamani", "Quispe", "Choque", "Flores", "Condori", "Gutiérrez"]),
        new("Colômbia", "Espanhol", 1.5, MeioEntradaBrasilEnum.Aerea, "Rio de Janeiro", "RJ", "CO",
            ["Bogotá", "Medellín", "Cali", "Barranquilla"],
            ["Santiago", "Julián", "Camilo", "Felipe"],
            ["Camila", "Laura", "Natalia", "Juliana"],
            ["Gómez", "Martínez", "Ramírez", "Ospina", "Restrepo"]),
        new("Angola", "Português", 1.5, MeioEntradaBrasilEnum.Aerea, "Guarulhos", "SP", "N",
            ["Luanda", "Benguela", "Huambo", "Lubango"],
            ["Domingos", "Manuel", "Adilson", "Edson"],
            ["Esperança", "Luzia", "Teresa", "Delfina"],
            ["dos Santos", "Neto", "Kiala", "Mbala", "Cardoso", "Lourenço"]),
        new("Síria", "Árabe", 1, MeioEntradaBrasilEnum.Aerea, "Guarulhos", "SP", "N",
            ["Damasco", "Aleppo", "Homs", "Latakia"],
            ["Ahmad", "Omar", "Khaled", "Yusuf", "Samir"],
            ["Fatima", "Rania", "Leila", "Nour", "Amal"],
            ["Al-Hassan", "Haddad", "Khoury", "Saleh", "Nasser"]),
        new("Afeganistão", "Dari", 1, MeioEntradaBrasilEnum.Aerea, "Guarulhos", "SP", "P",
            ["Cabul", "Herat", "Mazar-i-Sharif", "Kandahar"],
            ["Mohammad", "Farid", "Habib", "Jawad"],
            ["Zahra", "Maryam", "Farzana", "Soraya"],
            ["Rahimi", "Ahmadi", "Karimi", "Haidari", "Noori"]),
        new("Ucrânia", "Ucraniano", 1, MeioEntradaBrasilEnum.Aerea, "São José dos Pinhais", "PR", "FE",
            ["Kiev", "Kharkiv", "Odessa", "Lviv"],
            ["Oleksandr", "Dmytro", "Andriy", "Serhiy"],
            ["Olena", "Iryna", "Kateryna", "Oksana"],
            ["Shevchenko", "Kovalenko", "Bondarenko", "Melnyk", "Tkachenko"]),
        new("Senegal", "Wolof", 1, MeioEntradaBrasilEnum.Aerea, "Fortaleza", "CE", "A",
            ["Dakar", "Touba", "Thiès", "Saint-Louis"],
            ["Mamadou", "Cheikh", "Ousmane", "Abdoulaye"],
            ["Aminata", "Fatou", "Awa", "Mariama"],
            ["Diop", "Ndiaye", "Fall", "Sow", "Diallo"]),
        new("Peru", "Espanhol", 1, MeioEntradaBrasilEnum.Terrestre, "Assis Brasil", "AC", "PE",
            ["Lima", "Cusco", "Arequipa", "Trujillo"],
            ["Diego", "Renzo", "Óscar", "Martín"],
            ["Milagros", "Rocío", "Sofía", "Fiorella"],
            ["Huamán", "Vargas", "Torres", "Chávez"]),
        new("Cuba", "Espanhol", 1, MeioEntradaBrasilEnum.Aerea, "Guarulhos", "SP", "K",
            ["Havana", "Santiago de Cuba", "Camagüey", "Holguín"],
            ["Yoandry", "Alejandro", "Raúl", "Yasmani"],
            ["Yanelis", "Dayana", "Yaimara", "Elena"],
            ["Fernández", "Díaz", "Rivero", "Cabrera"]),
        new("Paraguai", "Espanhol", 1, MeioEntradaBrasilEnum.Terrestre, "Foz do Iguaçu", "PR", "PY",
            ["Assunção", "Ciudad del Este", "Encarnación"],
            ["Hugo", "Néstor", "Fabián"],
            ["Liz", "Mirian", "Romina"],
            ["Benítez", "Giménez", "Ayala", "Villalba"]),
        new("China", "Mandarim", 0.8, MeioEntradaBrasilEnum.Aerea, "Guarulhos", "SP", "E",
            ["Xangai", "Pequim", "Wenzhou", "Cantão"],
            ["Wei", "Hao", "Jun", "Lei"],
            ["Mei", "Xiu", "Yan", "Ling"],
            ["Wang", "Li", "Zhang", "Chen", "Liu"]),
    ];

    private static readonly Destino[] Destinos =
    [
        new("São Paulo", "SP", "01", "11", ["Bom Retiro", "Brás", "Pari", "Mooca", "Liberdade", "Bela Vista"]),
        new("Curitiba", "PR", "80", "41", ["Centro", "Boqueirão", "Cajuru", "Portão", "Água Verde"]),
        new("Florianópolis", "SC", "88", "48", ["Centro", "Trindade", "Estreito", "Capoeiras"]),
        new("Porto Alegre", "RS", "90", "51", ["Centro Histórico", "Partenon", "Sarandi", "Navegantes"]),
        new("Boa Vista", "RR", "69", "95", ["Centro", "Caimbé", "Pintolândia", "Asa Branca"]),
        new("Manaus", "AM", "69", "92", ["Centro", "Cidade Nova", "Compensa", "Flores"]),
        new("Belo Horizonte", "MG", "30", "31", ["Centro", "Barro Preto", "Floresta", "Lagoinha"]),
        new("Rio de Janeiro", "RJ", "20", "21", ["Centro", "Tijuca", "Méier", "Botafogo"]),
        new("Chapecó", "SC", "89", "49", ["Centro", "Efapi", "Passo dos Fortes"]),
    ];

    private static readonly string[] Logradouros =
    [
        "Rua das Flores", "Avenida Brasil", "Rua XV de Novembro", "Rua Sete de Setembro",
        "Avenida Getúlio Vargas", "Rua Marechal Deodoro", "Rua Tiradentes", "Avenida Paraná",
        "Rua São José", "Rua Santos Dumont", "Avenida Independência", "Rua Rui Barbosa",
    ];

    private static readonly string[] Ocupacoes =
    [
        "Pedreiro", "Cozinheira", "Costureira", "Auxiliar de produção", "Enfermeira",
        "Professor", "Engenheiro civil", "Motorista", "Vendedor", "Eletricista",
        "Cabeleireira", "Garçom", "Agricultor", "Técnico em informática", "Contadora",
        "Auxiliar de limpeza", "Mecânico", "Estudante", "Médica", "Soldador",
    ];

    private static readonly Dictionary<TipoAcaoImigranteEnum, string[]> AcoesPorTipo = new()
    {
        [TipoAcaoImigranteEnum.NovoPedido] =
        [
            "Abertura de pedido de autorização de residência",
            "Solicitação de emissão de CPF",
            "Pedido de Carteira de Trabalho Digital",
            "Agendamento na Polícia Federal para emissão do RNM",
            "Solicitação de refúgio protocolada no CONARE",
        ],
        [TipoAcaoImigranteEnum.AtualizacaoDados] =
        [
            "Atualização de endereço residencial",
            "Inclusão de comprovante de renda",
            "Atualização de telefone de contato",
            "Documentação complementar anexada ao processo",
            "Atualização do endereço de trabalho",
        ],
        [TipoAcaoImigranteEnum.CancelamentoPedido] =
        [
            "Agendamento na Polícia Federal cancelado a pedido do imigrante",
            "Pedido duplicado cancelado",
        ],
        [TipoAcaoImigranteEnum.FinalizacaoPedido] =
        [
            "CPF emitido e entregue ao imigrante",
            "RNM retirado na Polícia Federal",
            "Autorização de residência deferida",
            "Carteira de Trabalho Digital ativada",
        ],
        [TipoAcaoImigranteEnum.Outros] =
        [
            "Encaminhamento para curso de português",
            "Orientação sobre abertura de conta bancária",
            "Encaminhamento ao CRAS para cadastro no CadÚnico",
            "Encaminhamento para vaga de emprego",
        ],
    };

    private sealed record ModeloArquivo(TipoArquivoImigranteEnum Tipo, string Nome, string Titulo);

    private static readonly ModeloArquivo[] ModelosArquivo =
    [
        new(TipoArquivoImigranteEnum.Passaporte, "passaporte", "Passaporte"),
        new(TipoArquivoImigranteEnum.ComprovanteResidencia, "comprovante-residencia", "Comprovante de residencia"),
        new(TipoArquivoImigranteEnum.CertidaoNascimento, "certidao-nascimento", "Certidao de nascimento"),
        new(TipoArquivoImigranteEnum.ComprovanteRenda, "comprovante-renda", "Comprovante de renda"),
        new(TipoArquivoImigranteEnum.Rnm, "rnm", "Registro Nacional Migratorio"),
    ];

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var escopo = services.CreateScope();

        var db = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
        var storage = escopo.ServiceProvider.GetRequiredService<IArquivoStorage>();
        var logger = escopo.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(ImigranteDataSeeder));

        if (await db.Imigrantes.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Seed de imigrantes ignorado: já existem imigrantes no banco.");
            return;
        }

        var random = new Random(2026);
        var agora = DateTime.UtcNow;
        var emailsUsados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var totalAcoes = 0;
        var totalArquivos = 0;

        for (var i = 0; i < QuantidadeImigrantes; i++)
        {
            var pais = SortearPais(random);
            var destino = Escolher(random, Destinos);
            var feminino = random.NextDouble() < 0.5;

            var primeiroNome = Escolher(random, feminino ? pais.NomesFemininos : pais.NomesMasculinos);
            var sobrenomePai = Escolher(random, pais.Sobrenomes);
            var sobrenomeMae = Escolher(random, pais.Sobrenomes);
            var nome = $"{primeiroNome} {sobrenomeMae} {sobrenomePai}";

            // Cadastros enviesados para o presente: a curva do dashboard sobe e
            // o "novos este mês" nunca fica zerado.
            var diasAtras = (int)(365 * Math.Pow(random.NextDouble(), 1.6));
            var dataCadastro = agora
                .AddDays(-diasAtras)
                .AddMinutes(-random.Next(0, 8 * 60));

            var dataEntrada = dataCadastro.Date.AddDays(-random.Next(20, 4 * 365));
            var dataNascimento = dataEntrada.Date
                .AddYears(-random.Next(18, 58))
                .AddDays(-random.Next(0, 365));

            var status = SortearStatusCpf(random);
            var bairroCasa = Escolher(random, destino.Bairros);
            var bairroTrabalho = Escolher(random, destino.Bairros);

            var documento = pais.MeioEntrada == MeioEntradaBrasilEnum.Terrestre && random.NextDouble() < 0.35
                ? DocumentoViagemEnum.DocIdentidadeCivilEstrangeiro
                : DocumentoViagemEnum.Passaporte;

            var imigrante = new Imigrante(
                nome: nome,
                dataNascimento: dataNascimento,
                estadoCivil: (EstadoCivilEnum)random.Next(0, 4),
                cidadeOrigem: Escolher(random, pais.Cidades),
                paisOrigem: pais.Pais,
                idiomaPrincipal: pais.Idioma,
                email: GerarEmail(random, primeiroNome, sobrenomePai, emailsUsados),
                ocupacaoPrincipal: Escolher(random, Ocupacoes),
                statusEmissaoCPF: status,
                cpf: status == StatusEmissaoCPFEnum.Concluido ? GerarCpf(random) : null,
                nomeMae: $"{Escolher(random, pais.NomesFemininos)} {sobrenomeMae}",
                nomePai: $"{Escolher(random, pais.NomesMasculinos)} {sobrenomePai}",
                taxaRnm: random.NextDouble() < 0.6,
                documentoViagem: documento,
                paisEmissorDocumentoViagem: pais.Pais,
                numeroDocumentoViagem: $"{pais.PrefixoDocumento}{random.Next(1_000_000, 9_999_999)}",
                dataEntradaBrasil: dataEntrada,
                meioEntradaBrasil: pais.MeioEntrada,
                cidadeEntradaBrasil: pais.CidadeEntrada,
                ufEntradaBrasil: pais.UfEntrada,
                cep: GerarCep(random, destino),
                logradouro: Escolher(random, Logradouros),
                numero: random.Next(10, 2500),
                complemento: random.NextDouble() < 0.4 ? $"Apto {random.Next(1, 30)}{random.Next(1, 5)}" : null,
                bairro: bairroCasa,
                cidade: destino.Cidade,
                uf: destino.Uf,
                cepTrabalho: GerarCep(random, destino),
                logradouroTrabalho: Escolher(random, Logradouros),
                numeroTrabalho: random.Next(10, 3000),
                complementoTrabalho: random.NextDouble() < 0.3 ? $"Galpão {random.Next(1, 9)}" : null,
                bairroTrabalho: bairroTrabalho,
                cidadeTrabalho: destino.Cidade,
                ufTrabalho: destino.Uf,
                telefone: $"({destino.Ddd}) 9{random.Next(1000, 9999)}-{random.Next(1000, 9999)}");

            db.Imigrantes.Add(imigrante);

            // As datas de criação vêm de DateTime.UtcNow no construtor e não
            // têm setter público; o seed as reescreve direto no change tracker.
            db.Entry(imigrante).Property(x => x.DataCadastro).CurrentValue = dataCadastro;

            totalAcoes += AdicionarAcoes(db, random, imigrante.Id, dataCadastro, agora, status);
            totalArquivos += await AdicionarArquivosAsync(
                db, storage, random, imigrante.Id, primeiroNome, dataCadastro, agora, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seed concluído: {Imigrantes} imigrantes, {Acoes} ações e {Arquivos} documentos.",
            QuantidadeImigrantes, totalAcoes, totalArquivos);
    }

    private static int AdicionarAcoes(
        AppDbContext db, Random random, Guid imigranteId,
        DateTime dataCadastro, DateTime agora, StatusEmissaoCPFEnum status)
    {
        // Todo atendimento começa com um pedido aberto no dia do cadastro.
        var tipos = new List<TipoAcaoImigranteEnum> { TipoAcaoImigranteEnum.NovoPedido };

        var extras = random.Next(0, 4);
        for (var i = 0; i < extras; i++)
        {
            var sorteio = random.NextDouble();
            tipos.Add(sorteio switch
            {
                < 0.40 => TipoAcaoImigranteEnum.AtualizacaoDados,
                < 0.60 => TipoAcaoImigranteEnum.Outros,
                < 0.70 => TipoAcaoImigranteEnum.CancelamentoPedido,
                _ => TipoAcaoImigranteEnum.NovoPedido,
            });
        }

        if (status == StatusEmissaoCPFEnum.Concluido)
            tipos.Add(TipoAcaoImigranteEnum.FinalizacaoPedido);

        var data = dataCadastro;

        foreach (var tipo in tipos)
        {
            var acao = new ImigranteAcoes(imigranteId, Escolher(random, AcoesPorTipo[tipo]), tipo);
            db.ImigranteAcoes.Add(acao);
            db.Entry(acao).Property(x => x.DataRegistro).CurrentValue = data;

            // Próxima ação avança uma fração do tempo restante até hoje.
            var restante = agora - data;
            data = data.Add(TimeSpan.FromTicks((long)(restante.Ticks * random.NextDouble() * 0.6)));
        }

        return tipos.Count;
    }

    private static async Task<int> AdicionarArquivosAsync(
        AppDbContext db, IArquivoStorage storage, Random random, Guid imigranteId,
        string primeiroNome, DateTime dataCadastro, DateTime agora, CancellationToken cancellationToken)
    {
        if (random.NextDouble() < 0.2)
            return 0;

        var modelos = ModelosArquivo
            .OrderBy(_ => random.Next())
            .Take(random.Next(1, 4))
            .ToList();

        var slug = RemoverAcentos(primeiroNome).ToLowerInvariant();

        foreach (var modelo in modelos)
        {
            var nomeOriginal = $"{modelo.Nome}-{slug}.pdf";
            var conteudo = GerarPdf($"{modelo.Titulo} - documento ficticio de demonstracao");

            await using var stream = new MemoryStream(conteudo);
            var armazenado = await storage.SalvarAsync(
                stream, nomeOriginal, imigranteId, ImigranteArquivo.TamanhoMaximoBytes, cancellationToken);

            var arquivo = new ImigranteArquivo(
                imigranteId, nomeOriginal, armazenado.NomeArmazenado, armazenado.CaminhoRelativo,
                "application/pdf", armazenado.TamanhoBytes, armazenado.HashSha256, modelo.Tipo);

            db.ImigranteArquivos.Add(arquivo);

            var dataUpload = dataCadastro.Add(
                TimeSpan.FromTicks((long)((agora - dataCadastro).Ticks * random.NextDouble() * 0.3)));
            db.Entry(arquivo).Property(x => x.DataUpload).CurrentValue = dataUpload;
        }

        return modelos.Count;
    }

    private static PerfilPais SortearPais(Random random)
    {
        var alvo = random.NextDouble() * Paises.Sum(p => p.Peso);
        foreach (var pais in Paises)
        {
            alvo -= pais.Peso;
            if (alvo <= 0)
                return pais;
        }
        return Paises[^1];
    }

    private static StatusEmissaoCPFEnum SortearStatusCpf(Random random) => random.NextDouble() switch
    {
        < 0.45 => StatusEmissaoCPFEnum.Concluido,
        < 0.65 => StatusEmissaoCPFEnum.Pendente,
        < 0.80 => StatusEmissaoCPFEnum.FormularioPreenchido,
        < 0.95 => StatusEmissaoCPFEnum.AguardandoDocumentacao,
        _ => StatusEmissaoCPFEnum.NaoAplicavel,
    };

    private static T Escolher<T>(Random random, IReadOnlyList<T> opcoes) => opcoes[random.Next(opcoes.Count)];

    private static string GerarEmail(Random random, string nome, string sobrenome, HashSet<string> usados)
    {
        var baseEmail = $"{Slug(nome)}.{Slug(sobrenome)}";
        var email = $"{baseEmail}@exemplo.com";

        while (!usados.Add(email))
            email = $"{baseEmail}{random.Next(10, 99)}@exemplo.com";

        return email;

        static string Slug(string texto) =>
            new(RemoverAcentos(texto).ToLowerInvariant().Where(char.IsAsciiLetterOrDigit).ToArray());
    }

    private static string GerarCep(Random random, Destino destino) =>
        $"{destino.PrefixoCep}{random.Next(0, 1000):D3}-{random.Next(0, 1000):D3}";

    /// <summary>CPF com dígitos verificadores válidos, só os 11 dígitos (como a coluna guarda).</summary>
    private static string GerarCpf(Random random)
    {
        var digitos = Enumerable.Range(0, 9).Select(_ => random.Next(0, 10)).ToList();

        // Evita a sequência de dígitos repetidos, que o value object CPF rejeita.
        if (digitos.Distinct().Count() == 1)
            digitos[0] = (digitos[0] + 1) % 10;

        for (var posicao = 9; posicao <= 10; posicao++)
        {
            var soma = digitos.Select((d, i) => d * (posicao + 1 - i)).Sum();
            var resto = soma % 11;
            digitos.Add(resto < 2 ? 0 : 11 - resto);
        }

        return string.Concat(digitos);
    }

    private static string RemoverAcentos(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var semMarcas = decomposto
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray();
        return new string(semMarcas).Normalize(NormalizationForm.FormC);
    }

    /// <summary>
    /// PDF de uma página com uma linha de texto. Montado à mão para não trazer
    /// dependência só para o seed; os offsets da tabela xref são calculados.
    /// </summary>
    private static byte[] GerarPdf(string texto)
    {
        var textoSeguro = texto.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        var fluxo = $"BT /F1 18 Tf 72 720 Td ({textoSeguro}) Tj ET";

        string[] objetos =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>",
            $"<< /Length {fluxo.Length} >>\nstream\n{fluxo}\nendstream",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
        ];

        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>();

        for (var i = 0; i < objetos.Length; i++)
        {
            offsets.Add(pdf.Length);
            pdf.Append($"{i + 1} 0 obj\n{objetos[i]}\nendobj\n");
        }

        var inicioXref = pdf.Length;
        pdf.Append($"xref\n0 {objetos.Length + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
            pdf.Append($"{offset:D10} 00000 n \n");

        pdf.Append($"trailer\n<< /Size {objetos.Length + 1} /Root 1 0 R >>\nstartxref\n{inicioXref}\n%%EOF\n");

        // Todo o conteúdo é ASCII, então posição no StringBuilder == offset em bytes.
        return Encoding.ASCII.GetBytes(pdf.ToString());
    }
}
