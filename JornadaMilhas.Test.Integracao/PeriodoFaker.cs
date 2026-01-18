using Bogus;
using JornadaMilhasV1.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace JornadaMilhas.Test.Integracao
{
    public class PeriodoFaker : Faker<Periodo>
    {
        public PeriodoFaker()
        {
            CustomInstantiator(f =>
            {
                DateTime dataInicio = DataInicial ?? f.Date.Soon();
                DateTime dataFinal = DataFinal ?? dataInicio.AddDays(30);
                return new Periodo(dataInicio, dataFinal);
            });
        }

        public Periodo Build() => Generate();
        public DateTime? DataInicial { get; set; }
        public DateTime? DataFinal { get; set; }
    }
}
