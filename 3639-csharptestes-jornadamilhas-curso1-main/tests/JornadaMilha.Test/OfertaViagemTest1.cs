using JornadaMilhasV1.Modelos;

namespace JornadaMilha.Test
{
    public class OfertaViagemTest1
    {
        [Fact]
        public void TestandoOfertaValida()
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

        [Fact]
        public void TestandoOfertaComRotaNula()
        {
            
            Rota rota = null;
            Periodo periodo = new Periodo(new DateTime(2024, 12, 20), new DateTime(2024, 12, 30));
            double preco = 100.0;
            OfertaViagem oferta = new OfertaViagem(rota, periodo, preco);

            Assert.Contains("A oferta de viagem não possui rota ou período válidos.", oferta.Erros.Sumario);
            Assert.False(oferta.EhValido);
        }
    }
}
