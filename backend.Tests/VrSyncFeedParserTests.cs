using backend.Integracoes.Olx;

namespace backend.Tests
{
    public class VrSyncFeedParserTests
    {
        [Fact]
        public void Parse_LeListingsDoFeed()
        {
            const string xml = """
                <?xml version="1.0" encoding="UTF-8"?>
                <ListingDataFeed xmlns="http://www.vivareal.com/schemas/1.0/VRSync">
                  <Listings>
                    <Listing>
                      <ListingID>AP001</ListingID>
                      <Title>Apartamento no Centro</Title>
                      <TransactionType>For Sale</TransactionType>
                      <DetailViewUrl>https://www.olx.com.br/d/anuncio/ap001</DetailViewUrl>
                      <Media>
                        <Item medium="image">https://exemplo.com/2.jpg</Item>
                        <Item medium="image" primary="true">https://exemplo.com/1.jpg</Item>
                        <Item medium="video">https://youtube.com/x</Item>
                      </Media>
                      <Details>
                        <PropertyType>Residential / Apartment</PropertyType>
                        <Description>Lindo apartamento</Description>
                        <ListPrice currency="BRL">450000</ListPrice>
                        <LivingArea unit="square metres">70</LivingArea>
                        <Bedrooms>2</Bedrooms>
                        <Bathrooms>1</Bathrooms>
                        <Garage type="Parking Space">1</Garage>
                      </Details>
                      <Location>
                        <State abbreviation="PR">Paraná</State>
                        <City>Curitiba</City>
                        <Neighborhood>Centro</Neighborhood>
                      </Location>
                    </Listing>
                    <Listing>
                      <ListingID>CA002</ListingID>
                      <TransactionType>For Rent</TransactionType>
                      <Details><RentalPrice currency="BRL" period="Monthly">3200</RentalPrice></Details>
                    </Listing>
                  </Listings>
                </ListingDataFeed>
                """;

            var anuncios = VrSyncFeedParser.Parse(xml);

            Assert.Equal(2, anuncios.Count);
            var ap = anuncios[0];
            Assert.Equal("AP001", ap.Codigo);
            Assert.Equal(450000m, ap.Preco);
            Assert.Equal("Venda", ap.TipoNegocio);
            Assert.Equal("Apartamento", ap.TipoImovel);
            Assert.Equal("PR", ap.Uf);
            Assert.Equal(new[] { "https://exemplo.com/1.jpg", "https://exemplo.com/2.jpg" }, ap.Imagens);

            var casa = anuncios[1];
            Assert.Equal("Aluguel", casa.TipoNegocio);
            Assert.Equal(3200m, casa.Preco);
            Assert.Equal("Imóvel CA002", casa.Titulo);
        }
    }
}
