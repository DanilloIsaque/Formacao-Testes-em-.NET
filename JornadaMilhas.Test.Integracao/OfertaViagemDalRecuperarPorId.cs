using JornadaMilhas.Dados;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit.Abstractions;

namespace JornadaMilhas.Test.Integracao
{
    [Collection(nameof(ContextoCollection))]
    public class OfertaViagemDalRecuperarPorId 
    {
        private readonly JornadaMilhasContext context;
        public OfertaViagemDalRecuperarPorId(ITestOutputHelper output, ContextoFixture fixture)
        {
            context = fixture.Context;
            output.WriteLine(context.GetHashCode().ToString());
        }


        [Fact]
        public void RetornarNuloQuandoIdInexistente()
        {
            // Arrange
            var dal = new OfertaViagemDAL(context);
            // Act
            var ofertaRecuperada = dal.RecuperarPorId(-1);
            // Assert
            Assert.Null(ofertaRecuperada);
        }
    }
}
