using backend.Integracoes.Meta;
using backend.Integracoes.Olx;
using backend.Models;
using backend.Services;
using backend.Utils;

namespace backend.Tests
{
    public class ImovelRegrasTests
    {
        private static Imovel NovoImovel()
        {
            var imovel = new Imovel { Id = Guid.NewGuid() };
            ImovelRegras.AplicarAnuncio(imovel, new AnuncioOlx
            {
                Codigo = "123456789",
                Titulo = "Casa 3 quartos",
                Preco = 500000,
                Url = "https://sp.olx.com.br/imoveis/casa-123456789",
                Imagens = { "https://img.olx.com.br/1.jpg", "https://img.olx.com.br/2.jpg" },
                Quartos = 3,
                Cidade = "Santos",
            });
            ImovelRegras.AtualizarStatus(imovel);
            return imovel;
        }

        [Fact]
        public void ImovelNovo_FicaPendente()
        {
            Assert.Equal(StatusImovel.Pendente, NovoImovel().Status);
        }

        [Fact]
        public void AposEnvio_PrecoComCasasDecimaisDoBanco_FicaSincronizado()
        {
            var imovel = NovoImovel();
            imovel.AreaM2 = 120m;
            ImovelRegras.AtualizarStatus(imovel);

            // O PostgreSQL (numeric(14,2)) devolve o mesmo valor com 2 casas decimais
            imovel.Preco = 500000.00m;
            imovel.AreaM2 = 120.00m;
            imovel.HashEnviado = imovel.HashConteudo;
            ImovelRegras.AtualizarStatus(imovel);

            Assert.Equal(StatusImovel.Sincronizado, imovel.Status);
        }

        [Fact]
        public void AposEnvio_SemMudanca_FicaSincronizado_EComMudanca_VoltaPendente()
        {
            var imovel = NovoImovel();
            imovel.HashEnviado = imovel.HashConteudo;
            ImovelRegras.AtualizarStatus(imovel);
            Assert.Equal(StatusImovel.Sincronizado, imovel.Status);

            imovel.PrecoPersonalizado = 480000;
            ImovelRegras.AtualizarStatus(imovel);
            Assert.Equal(StatusImovel.Pendente, imovel.Status);
        }

        [Fact]
        public void RemovidoNaOlx_JaEnviado_FicaPendenteParaRemocao_NuncaEnviado_FicaRemovido()
        {
            var enviado = NovoImovel();
            enviado.HashEnviado = enviado.HashConteudo;
            enviado.RemovidoNaOlx = true;
            ImovelRegras.AtualizarStatus(enviado);
            Assert.Equal(StatusImovel.Pendente, enviado.Status);

            var naoEnviado = NovoImovel();
            naoEnviado.RemovidoNaOlx = true;
            ImovelRegras.AtualizarStatus(naoEnviado);
            Assert.Equal(StatusImovel.RemovidoDoCatalogo, naoEnviado.Status);
        }

        [Fact]
        public void DesmarcarSincronizacao_SemEnvio_FicaIgnorado()
        {
            var imovel = NovoImovel();
            imovel.SincronizarNoCatalogo = false;
            ImovelRegras.AtualizarStatus(imovel);
            Assert.Equal(StatusImovel.Ignorado, imovel.Status);
        }

        [Fact]
        public void MetaProdutoBuilder_MontaCamposObrigatorios()
        {
            var imovel = NovoImovel();
            var item = MetaProdutoBuilder.MontarAtualizacao(imovel, new Configuracao { Marca = "SyncImob" });

            Assert.Equal("UPDATE", item.Metodo);
            Assert.Equal("olx-123456789", item.Dados["id"]);
            Assert.Equal("500000.00 BRL", item.Dados["price"]);
            Assert.Equal("https://img.olx.com.br/1.jpg", item.Dados["image_link"]);
            Assert.Equal("https://img.olx.com.br/2.jpg", item.Dados["additional_image_link"]);
            Assert.Equal("SyncImob", item.Dados["brand"]);
            Assert.Contains("3 quarto(s)", (string)item.Dados["description"]!);
        }

        [Fact]
        public void MetaProdutoBuilder_SemPreco_LancaErro()
        {
            var imovel = NovoImovel();
            imovel.Preco = null;
            Assert.Throws<RegraNegocioException>(() => MetaProdutoBuilder.MontarAtualizacao(imovel, new Configuracao()));
        }

        [Fact]
        public void Vinculo_UsaRetailerIdDoProdutoExistente()
        {
            var imovel = NovoImovel();
            imovel.RetailerIdVinculado = "produto-antigo-42";
            Assert.Equal("produto-antigo-42", imovel.RetailerId);
        }
    }
}
