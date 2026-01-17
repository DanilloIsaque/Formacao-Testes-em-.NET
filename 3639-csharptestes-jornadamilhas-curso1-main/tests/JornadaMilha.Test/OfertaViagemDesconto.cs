using JornadaMilhasV1.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace JornadaMilha.Test
{
    public class OfertaViagemDesconto
    {
        [Fact]
        public void RetornaPrecoAtualizadoQuandoAplicadoDesconto()
        {
            //arrange
            Rota rota = new Rota("origem", "destinob");
            Periodo periodo = new Periodo(new DateTime(2026, 05, 01), new DateTime(2026, 05, 10));
            double precoOriginal = 1000.0;
            double desconto = 30.00;
            double precoComDesconto = precoOriginal - desconto;
            OfertaViagem oferta = new OfertaViagem(rota, periodo, precoOriginal);

            //act
            oferta.Desconto = desconto;

            //assert
            Assert.Equal(precoComDesconto, oferta.Preco);
        }

        [Theory]
        [InlineData(120,30)]
        [InlineData(100,30)]
        public void RetornaDescontoMaximoQuandoValorDescontoMaiorOuIgualQuePreco(double desconto, double precoComDesconto)
        {
            //arrange
            Rota rota = new Rota("origem", "destinob");
            Periodo periodo = new Periodo(new DateTime(2026, 05, 01), new DateTime(2026, 05, 10));
            double precoOriginal = 100.00;
            OfertaViagem oferta = new OfertaViagem(rota, periodo, precoOriginal);

            //act
            oferta.Desconto = desconto;

            //assert
            Assert.Equal(precoComDesconto, oferta.Preco, 0.001);  //tolerância de 0.001 para evitar problemas de precisão com ponto flutuante
        }
        [Fact]
        public void RetornaPrecoOriginalQuandoValorDescontoNegativo()
        {
            //arrange
            Rota rota = new Rota("OrigemA", "DestinoB");
            Periodo periodo = new Periodo(new DateTime(2024, 05, 01), new DateTime(2024, 05, 10));
            double precoOriginal = 100.00;
            double desconto = -20.00;
            double precoComDesconto = precoOriginal;
            OfertaViagem oferta = new OfertaViagem(rota, periodo, precoOriginal);

            //act
            oferta.Desconto = desconto;

            //assert
            Assert.Equal(precoComDesconto, oferta.Preco, 0.001);
        }
    }
}
