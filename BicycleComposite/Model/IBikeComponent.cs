using System;
using System.Collections.Generic;
using System.Text;

namespace BicycleComposite.Model
{
    public interface IBikeComponent
    {
        string GetName();
        decimal GetPrice();
        double GetWeight();
        string Display(int indent = 0);
    }
}
