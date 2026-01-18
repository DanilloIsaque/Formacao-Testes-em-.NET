using Bogus;
using JornadaMilhas.Dados;
using JornadaMilhasV1.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace JornadaMilhas.Test.Integracao
{
    public class ContextoFixture
    {
        public JornadaMilhasContext Context { get; private set; }
        public ContextoFixture()
        {
            var options = new DbContextOptionsBuilder<JornadaMilhasContext>().
              UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=JornadaMilhas;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False")
              .Options;
            Context = new JornadaMilhasContext(options);
        }   

        public void CriaDadosFake()
        {
            Periodo periodo = new PeriodoFaker().Build();
            

            var rota = new Rota("Curitiba", "São Paulo");

            var fakerOferta = new Faker<OfertaViagem>()
                .CustomInstantiator(f => new OfertaViagem(
                    rota,
                    new PeriodoFaker().Build(),
                    100 * f.Random.Int(1, 100))
                )
                .RuleFor(o => o.Desconto, f => 40)
                .RuleFor(o => o.Ativa, f => true);

            var lista = fakerOferta.Generate(200);
            Context.OfertasViagem.AddRange(lista);
            Context.SaveChanges();
        }

        public async Task LimpaDadosDoBanco()
        {
            Context.OfertasViagem.RemoveRange(Context.OfertasViagem);
            Context.Rotas.RemoveRange(Context.Rotas);
            await Context.SaveChangesAsync();

            Context.Database.ExecuteSqlRaw("DELETE FROM OfertasViagem");
            Context.Database.ExecuteSqlRaw("DELETE FROM Rotas");
        }
    }
}
