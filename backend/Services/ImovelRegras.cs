using backend.Integracoes.Olx;
using backend.Models;
using backend.Utils;

namespace backend.Services
{
    /// <summary>
    /// Regras centrais do ciclo de vida de um imóvel (importação → catálogo).
    /// Funções puras, sem acesso a banco, para facilitar testes.
    /// </summary>
    public static class ImovelRegras
    {
        /// <summary>Copia os dados de um anúncio da OLX para o imóvel.</summary>
        public static void AplicarAnuncio(Imovel imovel, AnuncioOlx anuncio)
        {
            imovel.CodigoOlx = anuncio.Codigo;
            imovel.Titulo = Cortar(anuncio.Titulo, 300) ?? string.Empty;
            imovel.Descricao = anuncio.Descricao;
            imovel.Preco = anuncio.Preco;
            imovel.TipoNegocio = Cortar(anuncio.TipoNegocio, 30);
            imovel.TipoImovel = Cortar(anuncio.TipoImovel, 80);
            imovel.Cidade = Cortar(anuncio.Cidade, 120);
            imovel.Bairro = Cortar(anuncio.Bairro, 120);
            imovel.Uf = anuncio.Uf is { Length: 2 } ? anuncio.Uf : null;
            imovel.Quartos = anuncio.Quartos;
            imovel.Banheiros = anuncio.Banheiros;
            imovel.Vagas = anuncio.Vagas;
            imovel.AreaM2 = anuncio.AreaM2;
            imovel.UrlAnuncio = Cortar(anuncio.Url, 600) ?? string.Empty;
            imovel.Imagens = anuncio.Imagens.Take(20).ToList();
            imovel.RemovidoNaOlx = false;
            imovel.UltimaImportacaoEm = DateTime.UtcNow;
        }

        /// <summary>
        /// Hash de tudo o que vai para o catálogo. Se mudar, o imóvel precisa ser reenviado.
        /// </summary>
        public static string CalcularHash(Imovel i) => HashHelper.Sha256(string.Join("|",
            i.RetailerId, i.TituloEfetivo, i.DescricaoEfetiva, Numero(i.PrecoEfetivo), i.TipoNegocio, i.TipoImovel,
            i.Cidade, i.Bairro, i.Uf, i.Quartos, i.Banheiros, i.Vagas, Numero(i.AreaM2), i.UrlAnuncio,
            string.Join(",", i.Imagens)));

        /// <summary>
        /// Decimal sem zeros à direita e sem depender da cultura: o banco (numeric(14,2)) devolve
        /// 450000.00 para o 450000 lido do anúncio, e o hash tem que ser o mesmo nos dois casos.
        /// </summary>
        private static string Numero(decimal? valor) =>
            valor?.ToString("0.##########", System.Globalization.CultureInfo.InvariantCulture) ?? "";

        /// <summary>Se o imóvel deveria estar visível no catálogo do WhatsApp.</summary>
        public static bool DeveEstarNoCatalogo(Imovel i) => i.Ativo && !i.RemovidoNaOlx && i.SincronizarNoCatalogo;

        /// <summary>
        /// Recalcula o hash e define o status de acordo com o que está (ou deveria estar) no catálogo.
        /// HashEnviado != null significa que o produto existe hoje no catálogo.
        /// </summary>
        public static void AtualizarStatus(Imovel i)
        {
            i.HashConteudo = CalcularHash(i);
            i.AtualizadoEm = DateTime.UtcNow;

            if (DeveEstarNoCatalogo(i))
            {
                i.Status = i.HashEnviado == i.HashConteudo && i.RetailerIdAnterior == null
                    ? StatusImovel.Sincronizado
                    : StatusImovel.Pendente;
                return;
            }

            if (i.HashEnviado != null || i.RetailerIdAnterior != null)
                i.Status = StatusImovel.Pendente; // precisa ser apagado do catálogo
            else
                i.Status = i.SincronizarNoCatalogo ? StatusImovel.RemovidoDoCatalogo : StatusImovel.Ignorado;
        }

        private static string? Cortar(string? texto, int max) =>
            texto == null ? null : texto.Length <= max ? texto : texto[..max];
    }
}
