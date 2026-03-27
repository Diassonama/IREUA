using IREUA.Domain.Entities;
using IREUA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Only seed if tables are empty
        if (await db.MembrosLideranca.AnyAsync()) return;

        // ── Liderança ──────────────────────────────────────────────────────────
        // Avatar helper: UI Avatars with IREUA brand colours (navy bg, gold text)
        static string Avatar(string nome) =>
            $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(nome)}&size=256&background=0D2240&color=C9A84C&bold=true&font-size=0.38&rounded=true";

        var lideranca = new[]
        {
            MembroLideranca.Criar("Pr. Samuel Kiala",    "Pastor Presidente",       1,
                fotoUrl: Avatar("Samuel Kiala"),
                biografiaCurta: "Teólogo formado pelo Seminário de Teologia de Angola. Lidera a IREUA há mais de 15 anos com visão missionária e pregação expositiva.",
                redesSociaisJson: """{"instagram":"@pr.samuelkiala","facebook":"SamuelKiala"}"""),

            MembroLideranca.Criar("Pr. João Domingos",   "Pastor Auxiliar",         2,
                fotoUrl: Avatar("João Domingos"),
                biografiaCurta: "Graduado em Teologia pela Universidade Agostinho Neto. Responsável pelo departamento de famílias e aconselhamento pastoral.",
                redesSociaisJson: """{"facebook":"JoaoDomingosIREUA"}"""),

            MembroLideranca.Criar("Diac. Maria Lopes",   "Diaconisa / Louvor",      3,
                fotoUrl: Avatar("Maria Lopes"),
                biografiaCurta: "Dirige o ministério de louvor e adoração há 8 anos, promovendo cultos centrados na Palavra.",
                redesSociaisJson: """{"instagram":"@marialopes.louvor"}"""),

            MembroLideranca.Criar("Éld. António Neto",   "Ancião Sénior",           4,
                fotoUrl: Avatar("António Neto"),
                biografiaCurta: "Ancião com 20 anos de serviço, responsável pela formação de novos membros e discipulado.",
                redesSociaisJson: null),

            MembroLideranca.Criar("Diac. Filomena Silva","Diaconisa / Assistência Social", 5,
                fotoUrl: Avatar("Filomena Silva"),
                biografiaCurta: "Coordena os programas de assistência à comunidade: cestas básicas, visitas a doentes e apoio a famílias carentes.",
                redesSociaisJson: null),

            MembroLideranca.Criar("Éld. Carlos Mbemba",  "Ancião / Jovens",         6,
                fotoUrl: Avatar("Carlos Mbemba"),
                biografiaCurta: "Lidera o ministério jovem com foco em evangelismo urbano e grupos de célula.",
                redesSociaisJson: """{"instagram":"@carlos.mbemba","facebook":"CarlosMbembaIREUA"}"""),
        };

        await db.MembrosLideranca.AddRangeAsync(lideranca);

        // ── Rubricas Diárias ───────────────────────────────────────────────────
        var rubricas = new[]
        {
            Rubrica.Criar(
                "A Paz que Excede Todo o Entendimento",
                "<p>No meio das tempestades da vida, Deus nos convida a confiar plenamente nEle. Filipenses 4:7 assegura-nos que a Sua paz, que excede todo o entendimento, guardará os nossos corações e as nossas mentes em Cristo Jesus.</p><p>Não se trata de uma paz que o mundo oferece — baseada em circunstâncias favoráveis —, mas de uma paz sobrenatural, que permanece mesmo quando tudo parece desmoronar.</p><p>Hoje, rende as tuas preocupações ao Senhor em oração e deixa que a paz de Deus faça a guarda do teu coração.</p>",
                DateTimeOffset.UtcNow.AddHours(-1),
                "Filipenses 4:6-7",
                categoria: "Fé"),

            Rubrica.Criar(
                "Construindo a Família sobre a Rocha",
                "<p>Jesus encerra o Sermão do Monte com uma imagem poderosa: o homem sábio que constrói a sua casa sobre a rocha. A família que é edificada sobre a Palavra de Deus resistirá às tempestades da vida.</p><p>Em Josué 24:15, Josué declara: <em>'Quanto a mim e à minha casa, serviremos ao Senhor.'</em> Esta é uma declaração de propósito familiar que deve marcar cada lar cristão.</p><p>Hoje, avalia os alicerces da tua família. A Palavra de Deus é o centro das vossas decisões?</p>",
                DateTimeOffset.UtcNow.AddDays(-1),
                "Mateus 7:24-25",
                categoria: "Família"),

            Rubrica.Criar(
                "O Poder Transformador da Oração",
                "<p>Tiago 5:16 declara que <em>'a oração fervorosa do justo pode muito.'</em> A oração não é uma formalidade religiosa — é uma conversa viva com o Deus vivo que move montanhas e transforma corações.</p><p>Elias era um homem com a mesma natureza que a nossa, e a sua oração fez com que a chuva caísse após três anos e meio de seca. Deus ainda responde à oração fiel!</p><p>Reserve hoje tempo de qualidade para orar — não apenas por pedidos, mas para adorar, agradecer e escutar a voz do Espírito.</p>",
                DateTimeOffset.UtcNow.AddDays(-2),
                "Tiago 5:16-18",
                categoria: "Oração"),

            Rubrica.Criar(
                "Fé que Move Montanhas",
                "<p>Em Mateus 17:20, Jesus diz que com fé do tamanho de um grão de mostarda podemos dizer a uma montanha que se mova — e ela se moverá. Que promessa extraordinária!</p><p>A fé bíblica não é crença em circunstâncias favoráveis. É confiança no carácter imutável de Deus, mesmo quando nada parece fazer sentido. Abraão creu contra toda a esperança (Rm 4:18).</p><p>Qual é a montanha que está diante de ti hoje? Leva-a ao Senhor com fé genuína.</p>",
                DateTimeOffset.UtcNow.AddDays(-3),
                "Mateus 17:20",
                categoria: "Fé"),

            Rubrica.Criar(
                "Evangelismo na Vizinhança",
                "<p>A Grande Comissão começa onde você está. Atos 1:8 diz: <em>'sereis minhas testemunhas em Jerusalém...'</em> — o lugar onde você mora é a sua primeira missão.</p><p>Muitos cristãos esperam pela grande oportunidade missionária enquanto ignoram os vizinhos, colegas e familiares que precisam do Evangelho. Hoje, ore por três pessoas ao seu redor que ainda não conhecem a Cristo.</p>",
                DateTimeOffset.UtcNow.AddDays(-4),
                "Atos 1:8",
                categoria: "Missões"),

            Rubrica.Criar(
                "Jovens: Propósito em Cristo",
                "<p>Jeremias 29:11 — <em>'Porque eu bem sei os planos que tenho para vós, diz o SENHOR; planos de paz, e não de mal, para vos dar um futuro e uma esperança.'</em></p><p>A juventude angolana enfrenta pressões enormes: desemprego, identidade, influências culturais. Mas a Palavra de Deus é clara: você tem um propósito divinamente traçado!</p><p>Se és jovem, não deixes que as circunstâncias definam o teu destino. Deixa que Deus o defina.</p>",
                DateTimeOffset.UtcNow.AddDays(-5),
                "Jeremias 29:11",
                categoria: "Jovens"),

            Rubrica.Criar(
                "Gratidão como Estilo de Vida",
                "<p>1 Tessalonicenses 5:18 ordena: <em>'Em tudo dai graças.'</em> Não em algumas coisas — em tudo. A gratidão não é apenas uma emoção, é uma disciplina espiritual que transforma a nossa perspectiva.</p><p>Estudos mostram que pessoas gratas são mais saudáveis, resilientes e relacionalmente mais saudáveis. A ciência finalmente confirma o que a Bíblia ensina há milénios!</p><p>Antes de dormir esta noite, escreva cinco coisas pelas quais é grato a Deus.</p>",
                DateTimeOffset.UtcNow.AddDays(-6),
                "1 Tessalonicenses 5:18",
                categoria: "Fé"),

            Rubrica.Criar(
                "Restauração Familiar",
                "<p>O livro de Rute é uma história bela de lealdade e restauração familiar. Rute disse a Noemi: <em>'Para onde tu fordes, eu irei.'</em> Este nível de compromisso familiar é um reflexo do compromisso de Deus connosco.</p><p>Muitas famílias em Angola estão fragmentadas por conflitos, pobreza ou separações. Mas Deus é o Deus da restauração! Ele pode reescrever histórias familiares dolorosas.</p>",
                DateTimeOffset.UtcNow.AddDays(-7),
                "Rute 1:16",
                categoria: "Família"),

            Rubrica.Criar(
                "Orando pelos Líderes da Nação",
                "<p>1 Timóteo 2:1-2 instrui-nos a orar <em>'por todos os homens, pelos reis e por todos os que têm autoridade.'</em> Esta é uma responsabilidade cristã que muitas vezes negligenciamos.</p><p>Angola enfrenta desafios enormes. Como cidadãos do Reino de Deus e de Angola, temos o privilégio e o dever de interceder pelos nossos líderes, para que vivamos vidas pacíficas e piedosas.</p>",
                DateTimeOffset.UtcNow.AddDays(-8),
                "1 Timóteo 2:1-2",
                categoria: "Oração"),

            Rubrica.Criar(
                "A Igreja: Corpo de Cristo",
                "<p>1 Coríntios 12 descreve a Igreja como um corpo com muitos membros, cada um com uma função essencial. Não há membros desnecessários no corpo de Cristo!</p><p>Na IREUA, valorizamos cada pessoa — do bebé recém-batizado ao ancião de 80 anos. Cada dom, cada serviço, cada oração contribui para a missão da Igreja.</p><p>Qual é o teu lugar neste corpo? Hoje é um bom dia para descobrir ou redescobrir o teu ministério.</p>",
                DateTimeOffset.UtcNow.AddDays(-9),
                "1 Coríntios 12:27",
                categoria: "Fé"),
        };

        await db.Rubricas.AddRangeAsync(rubricas);

        // ── Eventos ────────────────────────────────────────────────────────────
        var agora = DateTimeOffset.UtcNow;
        var eventos = new[]
        {
            Evento.Criar("Culto Dominical",
                agora.AddDays(3).Date.AddHours(9.5),
                "Culto de adoração com pregação expositiva e Santa Ceia.",
                agora.AddDays(3).Date.AddHours(12),
                "Templo Principal – IREUA", recorrente: true),

            Evento.Criar("Culto de Oração e Intercessão",
                agora.AddDays(7).Date.AddHours(19),
                "Momento especial de oração coletiva pela nação, famílias e missões.",
                agora.AddDays(7).Date.AddHours(21),
                "Sala de Oração – IREUA", recorrente: true),

            Evento.Criar("Estudo Bíblico – Grupo de Jovens",
                agora.AddDays(10).Date.AddHours(18),
                "Estudo do livro de Daniel: Fé em tempos de pressão.",
                agora.AddDays(10).Date.AddHours(20),
                "Sala Jovem – IREUA", recorrente: false),

            Evento.Criar("Conferência de Família 2026",
                agora.AddDays(17).Date.AddHours(8),
                "Tema: 'Família Sob a Graça'. Oradores convidados, workshops e louvor. Inscrições obrigatórias.",
                agora.AddDays(17).Date.AddHours(17),
                "Auditório Principal – IREUA", recorrente: false),

            Evento.Criar("Retiro Espiritual de Liderança",
                agora.AddDays(24).Date.AddHours(7),
                "Retiro anual da liderança para oração, visão e planeamento estratégico.",
                agora.AddDays(26).Date.AddHours(18),
                "Centro de Retiros – Belas, Luanda", recorrente: false),

            Evento.Criar("Culto de Evangelismo ao Ar Livre",
                agora.AddDays(31).Date.AddHours(10),
                "Culto aberto com pregação do Evangelho, louvor e distribuição de materiais bíblicos no Bairro.",
                agora.AddDays(31).Date.AddHours(13),
                "Largo do Bairro Benfica – Luanda", recorrente: false),

            Evento.Criar("Batismos e Apresentação de Crianças",
                agora.AddDays(35).Date.AddHours(9.5),
                "Cerimónia especial de batismo de novos membros e apresentação de bebés ao Senhor.",
                agora.AddDays(35).Date.AddHours(12),
                "Templo Principal – IREUA", recorrente: false),

            Evento.Criar("Seminário: Finanças Cristãs",
                agora.AddDays(42).Date.AddHours(14),
                "Como gerir as finanças à luz dos princípios bíblicos. Aberto à comunidade.",
                agora.AddDays(42).Date.AddHours(17),
                "Sala de Conferências – IREUA", recorrente: false),
        };

        await db.Eventos.AddRangeAsync(eventos);

        // ── Pedidos de Oração (exemplos já atendidos) ──────────────────────────
        var pedidos = new[]
        {
            PedidoOracao.Criar("Ana Domingos",
                "Por favor orem pela saúde da minha mãe que está internada. Os médicos dizem que a situação é grave.",
                "ana.domingos@email.com"),

            PedidoOracao.Criar("Manuel Cardoso",
                "Orem pela minha família — estamos a passar por dificuldades financeiras e precisamos da provisão de Deus.",
                null),

            PedidoOracao.Criar("Lurdes Neto",
                "Peço oração pela conversão do meu esposo. Há anos que oro por ele e não perde uma semana de ver a transmissão.",
                "lurdes.neto@gmail.com"),
        };

        await db.PedidosOracao.AddRangeAsync(pedidos);

        await db.SaveChangesAsync();
    }

    // ── Comunidades Seed ──────────────────────────────────────────────────────
    public static async Task SeedComunidadesAsync(AppDbContext db)
    {
        var comunidadesExistentes = await db.Comunidades
            .Include(c => c.Unidades)
            .ToListAsync();

        if (comunidadesExistentes.Count > 0)
        {
            var alterado = false;

            foreach (var comunidade in comunidadesExistentes)
            {
                if (!comunidade.Unidades.Any(u =>
                        string.Equals(u.TipoUnidade, "Ministerio", StringComparison.OrdinalIgnoreCase)))
                {
                    comunidade.Unidades.Add(new UnidadeIgreja
                    {
                        TipoUnidade = "Ministerio",
                        Nome = $"Ministério Local – {comunidade.Nome}",
                        LiderResponsavel = "Liderança Local",
                        EnderecoUnidade = comunidade.EnderecoCompleto,
                        Latitude = comunidade.Latitude,
                        Longitude = comunidade.Longitude,
                        QtdMembros = Math.Max(20, comunidade.QtdMembros / 20),
                        HorarioCultosJson = "{\"domingo\":\"10h00\",\"semana\":\"Quarta 19h00\"}",
                    });
                    alterado = true;
                }

                if (!comunidade.Unidades.Any(u =>
                        string.Equals(u.TipoUnidade, "Centro", StringComparison.OrdinalIgnoreCase)))
                {
                    comunidade.Unidades.Add(new UnidadeIgreja
                    {
                        TipoUnidade = "Centro",
                        Nome = $"Centro Comunitário – {comunidade.Nome}",
                        LiderResponsavel = "Coordenação Regional",
                        EnderecoUnidade = comunidade.EnderecoCompleto,
                        Latitude = comunidade.Latitude + 0.002m,
                        Longitude = comunidade.Longitude + 0.002m,
                        QtdMembros = 0,
                        HorarioCultosJson = "{\"domingo\":\"Não aplicável\",\"semana\":\"Segunda a Sexta\"}",
                    });
                    alterado = true;
                }

                if (!comunidade.Unidades.Any(u =>
                        string.Equals(u.TipoUnidade, "Congregacao", StringComparison.OrdinalIgnoreCase)))
                {
                    comunidade.Unidades.Add(new UnidadeIgreja
                    {
                        TipoUnidade = "Congregacao",
                        Nome = $"Congregação Local – {comunidade.Nome}",
                        LiderResponsavel = "Ancião Local",
                        EnderecoUnidade = comunidade.EnderecoCompleto,
                        Latitude = comunidade.Latitude - 0.003m,
                        Longitude = comunidade.Longitude - 0.003m,
                        QtdMembros = Math.Max(60, comunidade.QtdMembros / 8),
                        HorarioCultosJson = "{\"domingo\":\"09h00\",\"semana\":\"Quinta 19h00\"}",
                    });
                    alterado = true;
                }
            }

            if (alterado)
                await db.SaveChangesAsync();

            return;
        }

        static string Foto(string tema) =>
            $"https://source.unsplash.com/800x500/?church,angola,{Uri.EscapeDataString(tema)}";

        static string H(string domingo, string semana) =>
            $$"""{"domingo":"{{domingo}}","semana":"{{semana}}"}""";

        var comunidades = new List<Comunidade>
        {
            // ═══════════════════════════════════════════════════════════════
            // 1. SEDE CENTRAL – Luanda / Maianga
            // ═══════════════════════════════════════════════════════════════
            new Comunidade
            {
                Nome               = "Comunidade IREUA – Sede Central",
                Slogan             = "Raízes profundas, frutos abundantes",
                Descricao          = "A sede histórica da IREUA em Luanda, fundada em 1974. Coração administrativo e espiritual da denominação — referência de culto expositivo, formação teológica e missão urbana.",
                QtdPastores        = 3,
                QtdProfetas        = 2,
                QtdMembros         = 1200,
                CapacidadeAssentos = 1500,
                EnderecoCompleto   = "Rua Comandante Gika, 45 – Maianga, Luanda",
                Latitude           = -8.8147m,
                Longitude          = 13.2302m,
                Status             = StatusFuncionamento.Ativa,
                RedesSociaisJson   = """{"facebook":"IREUASedeCentral","instagram":"@ireua.sede","youtube":"IREUAOficial"}""",
                QrCodeDizimosUrl   = "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=IBAN-AO0600000123456789000",
                DataCriacao        = new DateTimeOffset(1974, 3, 15, 0, 0, 0, TimeSpan.Zero),
                Fotos = new List<GaleriaFoto>
                {
                    new() { Url = Foto("church+luanda"),  Legenda = "Templo principal – fachada" },
                    new() { Url = Foto("worship+angola"), Legenda = "Culto dominical lotado" },
                    new() { Url = Foto("baptism+church"), Legenda = "Cerimónia de batismos 2025" },
                    new() { Url = Foto("conference+church"), Legenda = "Conferência Anual IREUA" },
                },
                Unidades = new List<UnidadeIgreja>
                {
                    // Ministérios
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Louvor e Adoração",
                            LiderResponsavel="Diac. Maria Lopes",
                            EnderecoUnidade="Rua Comandante Gika, 45 – sala B",
                            Latitude=-8.8147m, Longitude=13.2302m, QtdMembros=45,
                            HorarioCultosJson=H("08h00 – ensaio geral","Quarta 19h00 – treino coral") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Jovens e Adolescentes",
                            LiderResponsavel="Éld. Carlos Mbemba",
                            EnderecoUnidade="Rua Comandante Gika, 45 – sala C",
                            Latitude=-8.8149m, Longitude=13.2304m, QtdMembros=160,
                            HorarioCultosJson=H("10h30 – culto jovem","Sábado 15h00 – células") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Intercessão",
                            LiderResponsavel="Irmã Conceição Dias",
                            EnderecoUnidade="Rua Comandante Gika, 45 – sala de oração",
                            Latitude=-8.8147m, Longitude=13.2301m, QtdMembros=55,
                            HorarioCultosJson=H("07h00 – oração matutina","Sexta 20h00 – vigília") },
                    // Centros
                    new() { TipoUnidade="Centro", Nome="Centro de Formação Bíblica",
                            LiderResponsavel="Pr. João Domingos",
                            EnderecoUnidade="Rua Comandante Gika, 47 – Maianga",
                            Latitude=-8.8150m, Longitude=13.2308m, QtdMembros=120,
                            HorarioCultosJson=H("14h00 – escola bíblica","Quarta 17h00 – turma avançada") },
                    new() { TipoUnidade="Centro", Nome="Centro de Aconselhamento Familiar",
                            LiderResponsavel="Pr. João Domingos",
                            EnderecoUnidade="Rua Comandante Gika, 49 – Maianga",
                            Latitude=-8.8152m, Longitude=13.2311m, QtdMembros=0,
                            HorarioCultosJson=H("Não aplicável","Terça e Quinta 09h–12h") },
                    // Congregações
                    new() { TipoUnidade="Congregacao", Nome="Congregação Rocha Pinto",
                            LiderResponsavel="Éld. António Neto",
                            EnderecoUnidade="Rua da Missão, 12 – Rocha Pinto",
                            Latitude=-8.8225m, Longitude=13.2411m, QtdMembros=210,
                            HorarioCultosJson=H("09h00","Quarta 19h30") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Bairro Mabor",
                            LiderResponsavel="Diác. Paulo Fernandes",
                            EnderecoUnidade="Av. Mabor, 33 – Luanda",
                            Latitude=-8.8198m, Longitude=13.2350m, QtdMembros=145,
                            HorarioCultosJson=H("10h00","Quinta 19h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Sambizanga",
                            LiderResponsavel="Diác. Esperança Luvualo",
                            EnderecoUnidade="Rua do Porto, 5 – Sambizanga",
                            Latitude=-8.8060m, Longitude=13.2440m, QtdMembros=180,
                            HorarioCultosJson=H("09h30","Quarta 18h30") },
                },
            },

            // ═══════════════════════════════════════════════════════════════
            // 2. RANGEL – Luanda
            // ═══════════════════════════════════════════════════════════════
            new Comunidade
            {
                Nome               = "Comunidade IREUA – Rangel",
                Slogan             = "Luz no coração da cidade",
                Descricao          = "Comunidade vibrante no bairro Rangel, conhecida pelo ministério de jovens e evangelismo de rua. Cresce com foco em discipulado e células familiares.",
                QtdPastores        = 2,
                QtdProfetas        = 1,
                QtdMembros         = 680,
                CapacidadeAssentos = 800,
                EnderecoCompleto   = "Av. Ho Chi Minh, 118 – Rangel, Luanda",
                Latitude           = -8.8389m,
                Longitude          = 13.2556m,
                Status             = StatusFuncionamento.Ativa,
                RedesSociaisJson   = """{"facebook":"IREUARangel","instagram":"@ireua.rangel"}""",
                QrCodeDizimosUrl   = "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=IBAN-AO0600000123456789001",
                DataCriacao        = new DateTimeOffset(1991, 6, 1, 0, 0, 0, TimeSpan.Zero),
                Fotos = new List<GaleriaFoto>
                {
                    new() { Url = Foto("young+church"),      Legenda = "Culto de jovens" },
                    new() { Url = Foto("street+evangelism"), Legenda = "Evangelismo na Av. Ho Chi Minh" },
                    new() { Url = Foto("worship+africa"),    Legenda = "Louvor ao ar livre" },
                },
                Unidades = new List<UnidadeIgreja>
                {
                    // Ministérios
                    new() { TipoUnidade="Ministerio", Nome="Ministério Jovem – Geração Próxima",
                            LiderResponsavel="Éld. Carlos Mbemba",
                            EnderecoUnidade="Av. Ho Chi Minh, 118 – Rangel",
                            Latitude=-8.8389m, Longitude=13.2556m, QtdMembros=180,
                            HorarioCultosJson=H("10h30 – culto jovem","Sábado 15h00 – célula") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Mulheres – Ester",
                            LiderResponsavel="Irmã Filomena Dala",
                            EnderecoUnidade="Av. Ho Chi Minh, 118 – sala 2",
                            Latitude=-8.8390m, Longitude=13.2558m, QtdMembros=95,
                            HorarioCultosJson=H("Não aplicável","Sábado 14h00 – encontro mensal") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Evangelismo Urbano",
                            LiderResponsavel="Diác. Geraldo Kimbo",
                            EnderecoUnidade="Av. Ho Chi Minh, 118 – Rangel",
                            Latitude=-8.8391m, Longitude=13.2555m, QtdMembros=40,
                            HorarioCultosJson=H("Não aplicável","Sábado 08h00 – saída para rua") },
                    // Centros
                    new() { TipoUnidade="Centro", Nome="Centro Comunitário Rangel",
                            LiderResponsavel="Diác. Filomena Silva",
                            EnderecoUnidade="Rua Central do Rangel, 22",
                            Latitude=-8.8375m, Longitude=13.2540m, QtdMembros=0,
                            HorarioCultosJson=H("Não aplicável","Segunda a Sexta 08h–16h") },
                    // Congregações
                    new() { TipoUnidade="Congregacao", Nome="Congregação Vila Alice",
                            LiderResponsavel="Diác. Filomena Silva",
                            EnderecoUnidade="Rua das Flores, 7 – Vila Alice",
                            Latitude=-8.8301m, Longitude=13.2488m, QtdMembros=135,
                            HorarioCultosJson=H("10h00","Quinta 19h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Bairro Marcal",
                            LiderResponsavel="Éld. Domingos Afonso",
                            EnderecoUnidade="Rua do Marcal, 14 – Luanda",
                            Latitude=-8.8420m, Longitude=13.2600m, QtdMembros=110,
                            HorarioCultosJson=H("09h00","Quarta 19h00") },
                },
            },

            // ═══════════════════════════════════════════════════════════════
            // 3. VIANA – Luanda
            // ═══════════════════════════════════════════════════════════════
            new Comunidade
            {
                Nome               = "Comunidade IREUA – Viana",
                Slogan             = "Crescendo juntos na fé",
                Descricao          = "Localizada no município de Viana, serve uma população em rápido crescimento. Forte presença em assistência social e educação cristã de crianças.",
                QtdPastores        = 2,
                QtdProfetas        = 1,
                QtdMembros         = 540,
                CapacidadeAssentos = 600,
                EnderecoCompleto   = "Estrada Nacional 230, KM 12 – Viana, Luanda",
                Latitude           = -8.9059m,
                Longitude          = 13.3736m,
                Status             = StatusFuncionamento.Ativa,
                RedesSociaisJson   = """{"facebook":"IREUAViana","instagram":"@ireua.viana"}""",
                QrCodeDizimosUrl   = "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=IBAN-AO0600000123456789002",
                DataCriacao        = new DateTimeOffset(2003, 9, 10, 0, 0, 0, TimeSpan.Zero),
                Fotos = new List<GaleriaFoto>
                {
                    new() { Url = Foto("children+sunday"),   Legenda = "Escola Dominical" },
                    new() { Url = Foto("community+service"), Legenda = "Distribuição de cestas básicas" },
                    new() { Url = Foto("prayer+africa"),     Legenda = "Semana de Oração 2025" },
                },
                Unidades = new List<UnidadeIgreja>
                {
                    // Ministérios
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Crianças – Sementes do Reino",
                            LiderResponsavel="Irmã Rosa Tchilemba",
                            EnderecoUnidade="EN 230, KM 12 – Viana",
                            Latitude=-8.9059m, Longitude=13.3736m, QtdMembros=95,
                            HorarioCultosJson=H("09h00 – escola dominical","Sábado 14h00 – atividades") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Assistência Social",
                            LiderResponsavel="Diác. Filomena Silva",
                            EnderecoUnidade="EN 230, KM 12 – Viana (galpão)",
                            Latitude=-8.9062m, Longitude=13.3740m, QtdMembros=30,
                            HorarioCultosJson=H("Não aplicável","Sábado 08h00 – entrega de apoio") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Louvor – Viana",
                            LiderResponsavel="Irmão Hélder Bento",
                            EnderecoUnidade="EN 230, KM 12 – Viana",
                            Latitude=-8.9058m, Longitude=13.3734m, QtdMembros=38,
                            HorarioCultosJson=H("08h30 – ensaio","Quinta 19h00 – treino") },
                    // Centros
                    new() { TipoUnidade="Centro", Nome="Centro de Alfabetização e Educação Cristã",
                            LiderResponsavel="Pr. Domingos Katumbi",
                            EnderecoUnidade="Rua A, Bairro Petrangol – Viana",
                            Latitude=-8.9040m, Longitude=13.3700m, QtdMembros=0,
                            HorarioCultosJson=H("Não aplicável","Segunda a Sexta 14h–18h") },
                    // Congregações
                    new() { TipoUnidade="Congregacao", Nome="Congregação Mulenvos de Cima",
                            LiderResponsavel="Diác. Pedro Nzinga",
                            EnderecoUnidade="Bairro Mulenvos de Cima, Rua B – Viana",
                            Latitude=-8.9189m, Longitude=13.3812m, QtdMembros=160,
                            HorarioCultosJson=H("08h30","Quarta 19h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Cacuaco Sul",
                            LiderResponsavel="Éld. Jorge Mbala",
                            EnderecoUnidade="Bairro 4 de Abril – Cacuaco",
                            Latitude=-8.7840m, Longitude=13.3660m, QtdMembros=125,
                            HorarioCultosJson=H("09h30","Quinta 19h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Sede do Kilombo",
                            LiderResponsavel="Diác. Rute Capitão",
                            EnderecoUnidade="Bairro Kilombo – Viana",
                            Latitude=-8.9300m, Longitude=13.3900m, QtdMembros=90,
                            HorarioCultosJson=H("10h00","Quarta 18h30") },
                },
            },

            // ═══════════════════════════════════════════════════════════════
            // 4. BENGUELA
            // ═══════════════════════════════════════════════════════════════
            new Comunidade
            {
                Nome               = "Comunidade IREUA – Benguela",
                Slogan             = "Onde a palavra encontra o mar",
                Descricao          = "Referência no centro do país, com forte ministério de louvor e programa de missões costeiras. Sede provincial da IREUA para Benguela e Lobito.",
                QtdPastores        = 2,
                QtdProfetas        = 2,
                QtdMembros         = 430,
                CapacidadeAssentos = 500,
                EnderecoCompleto   = "Rua Serpa Pinto, 22 – Centro, Benguela",
                Latitude           = -12.5763m,
                Longitude          = 13.4055m,
                Status             = StatusFuncionamento.Ativa,
                RedesSociaisJson   = """{"facebook":"IREUABenguela","instagram":"@ireua.benguela"}""",
                QrCodeDizimosUrl   = "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=IBAN-AO0600000123456789003",
                DataCriacao        = new DateTimeOffset(1998, 2, 20, 0, 0, 0, TimeSpan.Zero),
                Fotos = new List<GaleriaFoto>
                {
                    new() { Url = Foto("church+benguela"), Legenda = "Fachada do templo" },
                    new() { Url = Foto("praise+worship"),  Legenda = "Noite de louvor – praia" },
                    new() { Url = Foto("missions+africa"), Legenda = "Equipa de missões costeiras" },
                },
                Unidades = new List<UnidadeIgreja>
                {
                    // Ministérios
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Intercessão e Profecia",
                            LiderResponsavel="Prfta. Conceição Dias",
                            EnderecoUnidade="Rua Serpa Pinto, 22 – Benguela",
                            Latitude=-12.5763m, Longitude=13.4055m, QtdMembros=60,
                            HorarioCultosJson=H("07h00 – oração matutina","Sexta 20h00 – vigília") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Louvor – Benguela",
                            LiderResponsavel="Irmão Vasco Simão",
                            EnderecoUnidade="Rua Serpa Pinto, 22 – sala B",
                            Latitude=-12.5765m, Longitude=13.4057m, QtdMembros=42,
                            HorarioCultosJson=H("08h00 – ensaio","Quarta 19h00 – treino") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Jovens – Costa",
                            LiderResponsavel="Éld. Tiago Pereira",
                            EnderecoUnidade="Rua Serpa Pinto, 22 – sala C",
                            Latitude=-12.5762m, Longitude=13.4053m, QtdMembros=88,
                            HorarioCultosJson=H("10h30","Sábado 15h00 – célula") },
                    // Centros
                    new() { TipoUnidade="Centro", Nome="Centro de Missões Costeiras",
                            LiderResponsavel="Pr. Hélder Cassoma",
                            EnderecoUnidade="Av. da Independência, 5 – Benguela",
                            Latitude=-12.5721m, Longitude=13.4089m, QtdMembros=80,
                            HorarioCultosJson=H("Não aplicável","Segunda 08h00 – saída para aldeias") },
                    new() { TipoUnidade="Centro", Nome="Centro de Formação Pastoral – Benguela",
                            LiderResponsavel="Pr. Hélder Cassoma",
                            EnderecoUnidade="Rua do Comércio, 8 – Benguela",
                            Latitude=-12.5780m, Longitude=13.4070m, QtdMembros=0,
                            HorarioCultosJson=H("Não aplicável","Sexta 14h00 – formação") },
                    // Congregações
                    new() { TipoUnidade="Congregacao", Nome="Congregação Lobito Norte",
                            LiderResponsavel="Éld. Simão Katala",
                            EnderecoUnidade="Bairro 28 de Agosto – Lobito",
                            Latitude=-12.3567m, Longitude=13.5458m, QtdMembros=190,
                            HorarioCultosJson=H("10h00","Quarta 19h30") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Catumbela",
                            LiderResponsavel="Diác. Anabela Correia",
                            EnderecoUnidade="Rua Principal – Catumbela, Benguela",
                            Latitude=-12.4302m, Longitude=13.5480m, QtdMembros=115,
                            HorarioCultosJson=H("09h00","Quinta 19h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Baia Farta",
                            LiderResponsavel="Éld. Mateus Nonda",
                            EnderecoUnidade="Rua do Pescador – Baía Farta, Benguela",
                            Latitude=-12.6008m, Longitude=13.2008m, QtdMembros=75,
                            HorarioCultosJson=H("09h30","Quarta 18h00") },
                },
            },

            // ═══════════════════════════════════════════════════════════════
            // 5. HUAMBO
            // ═══════════════════════════════════════════════════════════════
            new Comunidade
            {
                Nome               = "Comunidade IREUA – Huambo",
                Slogan             = "No planalto central, firmes na fé",
                Descricao          = "No coração do planalto central angolano, cresce com ênfase em educação teológica e integração social de famílias deslocadas. Sede regional do planalto.",
                QtdPastores        = 2,
                QtdProfetas        = 1,
                QtdMembros         = 370,
                CapacidadeAssentos = 450,
                EnderecoCompleto   = "Rua Dr. António Agostinho Neto, 88 – Huambo",
                Latitude           = -12.7756m,
                Longitude          = 15.7392m,
                Status             = StatusFuncionamento.Ativa,
                RedesSociaisJson   = """{"facebook":"IREUAHuambo","instagram":"@ireua.huambo"}""",
                QrCodeDizimosUrl   = "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=IBAN-AO0600000123456789004",
                DataCriacao        = new DateTimeOffset(2000, 7, 5, 0, 0, 0, TimeSpan.Zero),
                Fotos = new List<GaleriaFoto>
                {
                    new() { Url = Foto("highland+church"),    Legenda = "Templo do Huambo" },
                    new() { Url = Foto("bible+study+africa"), Legenda = "Estudo bíblico semanal" },
                    new() { Url = Foto("family+church"),      Legenda = "Culto de família" },
                },
                Unidades = new List<UnidadeIgreja>
                {
                    // Ministérios
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Mulheres – Rute",
                            LiderResponsavel="Irmã Amélia Chicapa",
                            EnderecoUnidade="Rua Dr. A. Agostinho Neto, 88 – Huambo",
                            Latitude=-12.7756m, Longitude=15.7392m, QtdMembros=110,
                            HorarioCultosJson=H("Não aplicável","Sábado 14h00 – encontro de mulheres") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Louvor – Planalto",
                            LiderResponsavel="Irmão Samuel Chiteca",
                            EnderecoUnidade="Rua Dr. A. Agostinho Neto, 88 – sala B",
                            Latitude=-12.7758m, Longitude=15.7395m, QtdMembros=35,
                            HorarioCultosJson=H("08h00 – ensaio","Quinta 19h00 – treino") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Crianças – Huambo",
                            LiderResponsavel="Irmã Ana Catela",
                            EnderecoUnidade="Rua Dr. A. Agostinho Neto, 88 – sala C",
                            Latitude=-12.7755m, Longitude=15.7390m, QtdMembros=70,
                            HorarioCultosJson=H("09h00 – escola dominical","Sábado 14h00 – atividades") },
                    // Centros
                    new() { TipoUnidade="Centro", Nome="Centro Teológico do Planalto",
                            LiderResponsavel="Pr. Fernando Mussili",
                            EnderecoUnidade="Rua da Universidade, 3 – Huambo",
                            Latitude=-12.7730m, Longitude=15.7360m, QtdMembros=0,
                            HorarioCultosJson=H("Não aplicável","Segunda a Sexta 08h–12h") },
                    // Congregações
                    new() { TipoUnidade="Congregacao", Nome="Congregação Caála",
                            LiderResponsavel="Diác. Francisco Wambu",
                            EnderecoUnidade="Bairro Central – Caála, Huambo",
                            Latitude=-12.8512m, Longitude=15.5636m, QtdMembros=145,
                            HorarioCultosJson=H("09h30","Quinta 19h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Longonjo",
                            LiderResponsavel="Éld. Benedito Calei",
                            EnderecoUnidade="Rua Principal – Longonjo, Huambo",
                            Latitude=-12.9053m, Longitude=15.2533m, QtdMembros=88,
                            HorarioCultosJson=H("09h00","Quarta 18h30") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Ecunha",
                            LiderResponsavel="Diác. Luísa Canjange",
                            EnderecoUnidade="Bairro Missão – Ecunha, Huambo",
                            Latitude=-12.5500m, Longitude=15.8833m, QtdMembros=65,
                            HorarioCultosJson=H("10h00","Quarta 19h00") },
                },
            },

            // ═══════════════════════════════════════════════════════════════
            // 6. MALANJE – Em Reforma
            // ═══════════════════════════════════════════════════════════════
            new Comunidade
            {
                Nome               = "Comunidade IREUA – Malanje",
                Slogan             = "Reconstruindo com esperança",
                Descricao          = "Comunidade em processo de renovação das instalações e reorganização pastoral. Continua ativa em espaço provisório enquanto o novo templo é construído.",
                QtdPastores        = 1,
                QtdProfetas        = 1,
                QtdMembros         = 210,
                CapacidadeAssentos = 300,
                EnderecoCompleto   = "Av. 4 de Fevereiro, 34 – Malanje",
                Latitude           = -9.5354m,
                Longitude          = 16.3418m,
                Status             = StatusFuncionamento.EmReforma,
                RedesSociaisJson   = """{"facebook":"IREUAMalanje"}""",
                QrCodeDizimosUrl   = null,
                DataCriacao        = new DateTimeOffset(2008, 11, 12, 0, 0, 0, TimeSpan.Zero),
                Fotos = new List<GaleriaFoto>
                {
                    new() { Url = Foto("church+construction"), Legenda = "Obra do novo templo (2026)" },
                    new() { Url = Foto("worship+tent"),        Legenda = "Culto no espaço provisório" },
                },
                Unidades = new List<UnidadeIgreja>
                {
                    // Ministérios
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Apoio Social – Pão de Vida",
                            LiderResponsavel="Irmã Joana Malebo",
                            EnderecoUnidade="Av. 4 de Fevereiro, 34 – Malanje",
                            Latitude=-9.5354m, Longitude=16.3418m, QtdMembros=40,
                            HorarioCultosJson=H("Não aplicável","Sábado 08h00 – distribuição") },
                    new() { TipoUnidade="Ministerio", Nome="Ministério de Oração – Reconstrução",
                            LiderResponsavel="Pr. Armindo Kassanje",
                            EnderecoUnidade="Av. 4 de Fevereiro, 34 – Malanje",
                            Latitude=-9.5356m, Longitude=16.3420m, QtdMembros=25,
                            HorarioCultosJson=H("07h00 – oração","Sexta 19h00 – vigília de obra") },
                    // Centros
                    new() { TipoUnidade="Centro", Nome="Centro Provisório de Culto",
                            LiderResponsavel="Pr. Armindo Kassanje",
                            EnderecoUnidade="Rua da Igreja, 10 – Malanje (barracão)",
                            Latitude=-9.5340m, Longitude=16.3400m, QtdMembros=0,
                            HorarioCultosJson=H("09h00 – culto principal","Quarta 19h00") },
                    // Congregações
                    new() { TipoUnidade="Congregacao", Nome="Congregação Cacuso",
                            LiderResponsavel="Éld. Armando Lukombo",
                            EnderecoUnidade="Sede Municipal – Cacuso, Malanje",
                            Latitude=-9.4701m, Longitude=16.7355m, QtdMembros=90,
                            HorarioCultosJson=H("08h00","Quarta 18h00") },
                    new() { TipoUnidade="Congregacao", Nome="Congregação Kalandula",
                            LiderResponsavel="Diác. Manuel Cangulo",
                            EnderecoUnidade="Bairro da Missão – Kalandula, Malanje",
                            Latitude=-9.0667m, Longitude=16.0333m, QtdMembros=55,
                            HorarioCultosJson=H("09h00","Quinta 18h00") },
                },
            },
        };

        await db.Comunidades.AddRangeAsync(comunidades);
        await db.SaveChangesAsync();
    }

    // Updates fotoUrl for members that don't have one yet (safe to re-run)
    public static async Task UpdateAvatarsAsync(AppDbContext db)
    {
        static string Avatar(string nome) =>
            $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(nome)}&size=256&background=0D2240&color=C9A84C&bold=true&font-size=0.38&rounded=true";

        var membros = await db.MembrosLideranca
            .Where(m => m.FotoUrl == null || m.FotoUrl == "")
            .ToListAsync();

        foreach (var m in membros)
            m.AtualizarFoto(Avatar(m.Nome));

        if (membros.Count > 0)
            await db.SaveChangesAsync();
    }
}
