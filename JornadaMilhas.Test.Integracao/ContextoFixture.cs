using JornadaMilhas.Dados;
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

    }
}
