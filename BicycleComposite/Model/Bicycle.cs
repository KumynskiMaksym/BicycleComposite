using System;
using System.Collections.Generic;
using System.Text;

namespace BicycleComposite.Model
{
    public sealed class Bicycle
    {
        public BikeAssembly Root { get; }

        public Bicycle(string name = "Bicycle")
        {
            Root = new BikeAssembly(name);
        }
    }
}
