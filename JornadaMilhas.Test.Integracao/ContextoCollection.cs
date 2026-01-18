using System;
using System.Collections.Generic;
using System.Text;

namespace JornadaMilhas.Test.Integracao
{
    [CollectionDefinition(nameof(ContextoCollection))]
    public class ContextoCollection : ICollectionFixture<ContextoFixture>
    {
    }
}
