using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using backend.Integracoes.Meta;
using backend.Models;

namespace backend.Services
{
    /// <summary>Um imóvel que provavelmente já está no catálogo como o produto indicado.</summary>
    public record SugestaoConciliacao(Imovel Imovel, ProdutoCatalogoMeta Produto, int Pontuacao, List<string> Motivos);

    /// <summary>
    /// Compara os imóveis lidos dos portais com os produtos que já existem no catálogo do
    /// WhatsApp (cadastrados à mão), para não criar o mesmo imóvel duas vezes.
    ///
    /// Cada par recebe uma pontuação de 0 a 100: código do anúncio igual, mesmo preço,
    /// nome parecido, mesma área e mesmo bairro. Cada produto é sugerido para um imóvel só.
    /// </summary>
    public static partial class ConciliacaoRegras
    {
        /// <summary>A partir desta pontuação o par é tratado como "provavelmente o mesmo imóvel".</summary>
        public const int PontuacaoMinima = 50;

        private static readonly HashSet<string> PalavrasIgnoradas = new()
        {
            "para", "com", "comprar", "alugar", "venda", "aluguel", "vende", "vendo", "imovel", "imoveis",
            "das", "dos", "uma", "por", "sem", "the", "and", "otimo", "otima", "lindo", "linda", "excelente",
        };

        public static List<SugestaoConciliacao> Sugerir(IEnumerable<Imovel> imoveis, IEnumerable<ProdutoCatalogoMeta> produtos)
        {
            var listaProdutos = produtos.ToList();
            var pares = new List<SugestaoConciliacao>();

            foreach (var imovel in imoveis)
            {
                foreach (var produto in listaProdutos)
                {
                    var (pontos, motivos) = Pontuar(imovel, produto);
                    if (pontos >= PontuacaoMinima) pares.Add(new SugestaoConciliacao(imovel, produto, pontos, motivos));
                }
            }

            // Fica com os melhores pares, sem repetir imóvel nem produto
            var imoveisUsados = new HashSet<Guid>();
            var produtosUsados = new HashSet<string>();
            var resultado = new List<SugestaoConciliacao>();

            foreach (var par in pares.OrderByDescending(p => p.Pontuacao))
            {
                if (imoveisUsados.Contains(par.Imovel.Id) || produtosUsados.Contains(par.Produto.Id)) continue;
                imoveisUsados.Add(par.Imovel.Id);
                produtosUsados.Add(par.Produto.Id);
                resultado.Add(par);
            }

            return resultado;
        }

        public static (int Pontos, List<string> Motivos) Pontuar(Imovel imovel, ProdutoCatalogoMeta produto)
        {
            var motivos = new List<string>();
            var pontos = 0;

            // 1. O código do anúncio aparece no ID do conteúdo ou no link do produto
            var codigo = imovel.CodigoOlx;
            if (codigo.Length >= 5 &&
                ((produto.RetailerId?.Contains(codigo, StringComparison.OrdinalIgnoreCase) ?? false) ||
                 (produto.Url?.Contains(codigo, StringComparison.OrdinalIgnoreCase) ?? false)))
            {
                return (100, new List<string> { "mesmo código do anúncio" });
            }

            // 2. Preço
            var precoProduto = PrecoDoProduto(produto.Preco);
            var precoImovel = imovel.PrecoEfetivo;
            if (precoProduto is > 0 && precoImovel is > 0)
            {
                var diferenca = Math.Abs(precoProduto.Value - precoImovel.Value) / precoImovel.Value;
                if (diferenca == 0) { pontos += 35; motivos.Add("mesmo preço"); }
                else if (diferenca <= 0.05m) { pontos += 20; motivos.Add("preço parecido"); }
            }

            // 3. Nome
            var palavrasProduto = Palavras(produto.Nome);
            var palavrasImovel = Palavras($"{imovel.TituloEfetivo} {imovel.Titulo} {imovel.Bairro} {imovel.Cidade} {imovel.TipoImovel}");
            if (palavrasProduto.Count > 0 && palavrasImovel.Count > 0)
            {
                var comuns = palavrasProduto.Count(palavrasImovel.Contains);
                var semelhanca = (decimal)comuns / palavrasProduto.Count;
                if (semelhanca >= 0.3m)
                {
                    pontos += (int)Math.Round(40 * semelhanca);
                    motivos.Add($"nome parecido ({semelhanca:P0})");
                }
            }

            // 4. Área citada no nome do produto (ex.: "78m²")
            var nomeProduto = Normalizar(produto.Nome);
            if (imovel.AreaM2 is > 0)
            {
                foreach (Match m in AreaNoTexto().Matches(nomeProduto))
                {
                    if (decimal.TryParse(m.Groups[1].Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var area) &&
                        Math.Abs(area - imovel.AreaM2.Value) < 1)
                    {
                        pontos += 15;
                        motivos.Add("mesma área");
                        break;
                    }
                }
            }

            // 5. Bairro citado no nome do produto
            var bairro = Normalizar(imovel.Bairro);
            if (bairro.Length >= 4 && nomeProduto.Contains(bairro))
            {
                pontos += 10;
                motivos.Add("mesmo bairro");
            }

            return (Math.Min(pontos, 99), motivos);
        }

        /// <summary>
        /// Lê o preço como a Meta devolve ("R$385.000,00", "BRL385,000.00", "385000 BRL"...).
        /// O último separador seguido de 1 ou 2 dígitos é o decimal; os outros são de milhar.
        /// </summary>
        public static decimal? PrecoDoProduto(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            var limpo = Regex.Replace(texto, @"[^\d,\.]", "");
            if (limpo.Length == 0) return null;

            var ultimo = limpo.LastIndexOfAny(new[] { ',', '.' });
            string inteiro, centavos = "0";
            if (ultimo >= 0 && limpo.Length - ultimo - 1 is 1 or 2)
            {
                inteiro = limpo[..ultimo];
                centavos = limpo[(ultimo + 1)..];
            }
            else
            {
                inteiro = limpo;
            }

            inteiro = inteiro.Replace(",", "").Replace(".", "");
            return decimal.TryParse($"{(inteiro.Length == 0 ? "0" : inteiro)}.{centavos}", NumberStyles.Number, CultureInfo.InvariantCulture, out var valor)
                ? valor
                : null;
        }

        private static HashSet<string> Palavras(string? texto) =>
            PalavraOuNumero().Matches(Normalizar(texto))
                .Select(m => m.Value)
                .Where(p => (p.Length >= 3 || p.All(char.IsDigit)) && !PalavrasIgnoradas.Contains(p))
                .ToHashSet();

        /// <summary>Minúsculas, sem acentos.</summary>
        public static string Normalizar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            var decomposto = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposto.Length);
            foreach (var c in decomposto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        [GeneratedRegex(@"[a-z0-9]+")]
        private static partial Regex PalavraOuNumero();

        [GeneratedRegex(@"(\d+(?:[.,]\d+)?)\s*(?:m2|m²|metros)")]
        private static partial Regex AreaNoTexto();
    }
}
