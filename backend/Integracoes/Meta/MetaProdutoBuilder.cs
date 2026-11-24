using System.Globalization;
using System.Text;
using backend.Models;
using backend.Utils;

namespace backend.Integracoes.Meta
{
    /// <summary>
    /// Converte um Imovel no formato de produto exigido pelo catálogo da Meta
    /// (o mesmo catálogo exibido no WhatsApp Business).
    /// </summary>
    public static class MetaProdutoBuilder
    {
        private const int MaxTitulo = 150;
        private const int MaxDescricao = 9999;
        private const int MaxImagensAdicionais = 19;

        public static ItemLoteMeta MontarAtualizacao(Imovel imovel, Configuracao config)
        {
            var preco = imovel.PrecoEfetivo
                ?? throw new RegraNegocioException("Anúncio sem preço. Informe um preço personalizado no painel.");

            var imagens = imovel.Imagens.Where(i => i.StartsWith("https://")).ToList();
            if (imagens.Count == 0)
                throw new RegraNegocioException("Anúncio sem foto (a Meta exige pelo menos uma imagem https).");

            var dados = new Dictionary<string, object?>
            {
                ["id"] = imovel.RetailerId,
                ["title"] = Cortar(imovel.TituloEfetivo, MaxTitulo),
                ["description"] = Cortar(MontarDescricao(imovel), MaxDescricao),
                ["availability"] = "in stock",
                ["condition"] = "new",
                ["price"] = preco.ToString("0.00", CultureInfo.InvariantCulture) + " BRL",
                ["link"] = string.IsNullOrWhiteSpace(imovel.UrlAnuncio) ? "https://www.olx.com.br/" : imovel.UrlAnuncio,
                ["image_link"] = imagens[0],
                ["brand"] = config.Marca,
                ["product_type"] = string.IsNullOrWhiteSpace(imovel.TipoImovel) ? "Imóveis" : $"Imóveis > {imovel.TipoImovel}",
            };

            if (imagens.Count > 1)
                dados["additional_image_link"] = string.Join(",", imagens.Skip(1).Take(MaxImagensAdicionais));
            if (!string.IsNullOrWhiteSpace(imovel.TipoNegocio)) dados["custom_label_0"] = imovel.TipoNegocio;
            if (!string.IsNullOrWhiteSpace(imovel.Cidade)) dados["custom_label_1"] = Cortar(imovel.Cidade, 100);
            if (!string.IsNullOrWhiteSpace(imovel.Bairro)) dados["custom_label_2"] = Cortar(imovel.Bairro, 100);

            return new ItemLoteMeta { Metodo = "UPDATE", Dados = dados };
        }

        public static ItemLoteMeta MontarRemocao(string retailerId) =>
            new() { Metodo = "DELETE", Dados = new Dictionary<string, object?> { ["id"] = retailerId } };

        /// <summary>
        /// Descrição do anúncio + resumo das características + link para a OLX.
        /// </summary>
        public static string MontarDescricao(Imovel imovel)
        {
            var sb = new StringBuilder();
            var descricao = imovel.DescricaoEfetiva?.Trim();
            sb.AppendLine(string.IsNullOrWhiteSpace(descricao) ? imovel.TituloEfetivo : descricao);

            var caracteristicas = new List<string>();
            if (!string.IsNullOrWhiteSpace(imovel.TipoNegocio)) caracteristicas.Add(imovel.TipoNegocio);
            if (!string.IsNullOrWhiteSpace(imovel.TipoImovel)) caracteristicas.Add(imovel.TipoImovel);
            if (imovel.Quartos.HasValue) caracteristicas.Add($"{imovel.Quartos} quarto(s)");
            if (imovel.Banheiros.HasValue) caracteristicas.Add($"{imovel.Banheiros} banheiro(s)");
            if (imovel.Vagas.HasValue) caracteristicas.Add($"{imovel.Vagas} vaga(s)");
            if (imovel.AreaM2.HasValue) caracteristicas.Add($"{imovel.AreaM2:0.##} m²");

            if (caracteristicas.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine(string.Join(" | ", caracteristicas));
            }

            var local = string.Join(", ", new[] { imovel.Bairro, imovel.Cidade }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (!string.IsNullOrWhiteSpace(imovel.Uf)) local += $" - {imovel.Uf}";
            if (!string.IsNullOrWhiteSpace(local)) sb.AppendLine($"Localização: {local.Trim(' ', '-')}");

            if (!string.IsNullOrWhiteSpace(imovel.UrlAnuncio)) sb.AppendLine($"Anúncio completo: {imovel.UrlAnuncio}");
            sb.Append($"Cód. {imovel.CodigoOlx}");

            return sb.ToString().Trim();
        }

        private static string Cortar(string texto, int max) =>
            texto.Length <= max ? texto : texto[..(max - 1)] + "…";
    }
}
