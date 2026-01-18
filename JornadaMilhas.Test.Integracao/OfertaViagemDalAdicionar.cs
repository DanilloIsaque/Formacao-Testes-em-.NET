using JornadaMilhas.Dados;
using JornadaMilhasV1.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace JornadaMilhas.Test.Integracao
{
    [Collection(nameof(ContextoCollection))] // compartilhar recurso em mais de uma  classe
    //Class fixture - compartilhar recurso dentro da mesma  classe
    public class OfertaViagemDalAdicionar 
    {
        private readonly JornadaMilhasContext context;

        public OfertaViagemDalAdicionar(ITestOutputHelper output, 
            ContextoFixture fixture)
        {
            context = fixture.Context;
            output.WriteLine(context.GetHashCode().ToString());

        }



        public void RegistrarOfertaNoBanco()
        {
            Rota rota = new Rota("SP", "RJ");
            Periodo periodo = new Periodo(new DateTime(2024,8,20), new DateTime(2024, 8, 30));

            double preco = 350;

            var oferta = new OfertaViagem(rota, periodo, preco);
            var dal = new OfertaViagemDAL(context);
            
            dal.Adicionar(oferta);

            var ofertaIncluida = dal.RecuperarPorId(oferta.Id);
            Assert.NotNull(ofertaIncluida);
            Assert.Equal(ofertaIncluida.Preco, oferta.Preco, 0.001);
        }

        public void RegistrarOfertaNoBancoComInformacoesCorretas()
        {
            Rota rota = new Rota("SP", "RJ");
            Periodo periodo = new Periodo(new DateTime(2024, 8, 20), new DateTime(2024, 8, 30));

            double preco = 350;

            var oferta = new OfertaViagem(rota, periodo, preco);
            var dal = new OfertaViagemDAL(context);

            dal.Adicionar(oferta);

            var ofertaIncluida = dal.RecuperarPorId(oferta.Id);
            Assert.Equal(ofertaIncluida.Rota.Origem, oferta.Rota.Origem);
            Assert.Equal(ofertaIncluida.Rota.Destino, oferta.Rota.Destino);
            Assert.Equal(ofertaIncluida.Periodo.DataInicial, oferta.Periodo.DataInicial);
            Assert.Equal(ofertaIncluida.Periodo.DataFinal, oferta.Periodo.DataFinal);
            Assert.Equal(ofertaIncluida.Preco, oferta.Preco, 0.001);

        }
    }
}
