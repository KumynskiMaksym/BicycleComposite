using System;
using System.Collections.Generic;
using System.Text;

namespace BicycleComposite.Model
{
    public sealed class BikePart : IBikeComponent
    {
        private readonly string name;
        private readonly decimal price;
        private readonly double weight;

        public BikePart(string name, decimal price, double weight)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
            if (weight < 0) throw new ArgumentOutOfRangeException(nameof(weight));

            this.name = name;
            this.price = price;
            this.weight = weight;
        }

        public string GetName() => name;
        public decimal GetPrice() => price;
        public double GetWeight() => weight;

        public string Display(int indent = 0)
        {
            var pad = new string(' ', indent * 2);
            return $"{pad}- {name} | {price:0.00} грн | {weight:0.###} кг";
        }

        public override string ToString() => name;
    }
}
