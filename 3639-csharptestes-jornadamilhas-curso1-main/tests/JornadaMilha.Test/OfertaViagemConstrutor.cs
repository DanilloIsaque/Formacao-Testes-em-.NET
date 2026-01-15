using JornadaMilhasV1.Modelos;

namespace JornadaMilha.Test
{
    public class OfertaViagemConstrutor
    {
        [Fact]
        public void RetornaOfertaValidaQuandoDadosValidos()
        {
            //cenario - arrange
            Rota rota = new Rota("São Paulo", "Rio de Janeiro");
            Periodo periodo = new Periodo(new DateTime(2024, 12, 20), new DateTime(2024, 12, 30));
            double preco = 100.0;
            var validacao = true;
            //acao - act
            OfertaViagem oferta = new OfertaViagem(rota,periodo, preco);

            //validacao - assert
            Assert.Equal(validacao, oferta.EhValido);
        }

        [Theory]
        [InlineData("", null, "2024-01-01", "2024-02-01", 0, false)]
        [InlineData("Origem", "Destino", "2024-12-20", "2024-12-30", 100, true)]
        public void RetornaOfertaValidaQuandoDadosValidosTheory(string origem, string destino, string dataInicio, string DataFim,
            double preco, bool validacao)
        {
            //cenario - arrange
            Rota rota = new Rota(origem,destino);
            Periodo periodo = new Periodo(DateTime.Parse(dataInicio), DateTime.Parse(DataFim));
            //acao - act
            OfertaViagem oferta = new OfertaViagem(rota, periodo, preco);

            //validacao - assert
            Assert.Equal(validacao, oferta.EhValido);
        }

        [Fact]
        public void RetornaMensagemDeErroDeRotaOuPeriodoInvalidosQuandoRotaNula()
        {

            Rota rota = new Rota("Origem", "Destino");
            Periodo periodo = new Periodo(new DateTime(2024, 12, 20), new DateTime(2024, 7, 30));
            double preco = -450;
            OfertaViagem oferta = new OfertaViagem(rota, periodo, preco);

            Assert.Contains("A oferta de viagem não possui rota ou período válidos.", oferta.Erros.Sumario);
            Assert.False(oferta.EhValido);
        }
        [Fact]
        public void RetornaMensagemDeErroDePrecoInvalidoQuandoPrecoMenorQueZero()
        {

            //arrange
            Rota rota = null;
            Periodo periodo = new Periodo(new DateTime(2024, 12, 20), new DateTime(2024, 12, 30));
            double preco = 100.0;

            //act
            OfertaViagem oferta = new OfertaViagem(rota, periodo, preco);

            //assert
            Assert.Contains("O preço da oferta de viagem deve ser maior que zero.", oferta.Erros.Sumario);
        }
    }
}
