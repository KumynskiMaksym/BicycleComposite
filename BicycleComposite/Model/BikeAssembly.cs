using System;
using System.Collections.Generic;
using System.Text;

namespace BicycleComposite.Model
{
    public sealed class BikeAssembly : IBikeComponent
    {
        private readonly string name;
        private readonly List<IBikeComponent> children = new();

        public BikeAssembly(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            this.name = name;
        }

        public IReadOnlyList<IBikeComponent> Children => children;

        public void Add(IBikeComponent child)
        {
            if (child is null) throw new ArgumentNullException(nameof(child));
            children.Add(child);
        }

        public void Remove(IBikeComponent child)
        {
            if (child is null) return;
            children.Remove(child);
        }
        public void Clear() => children.Clear();

        public string GetName() => name;

        public decimal GetPrice()
        {
            decimal sum = 0;
            foreach (var c in children) sum += c.GetPrice();
            return sum;
        }

        public double GetWeight()
        {
            double sum = 0;
            foreach (var c in children) sum += c.GetWeight();
            return sum;
        }

        public string Display(int indent = 0)
        {
            var pad = new string(' ', indent * 2);
            var sb = new StringBuilder();
            sb.AppendLine($"{pad}+ {name} | {GetPrice():0.00} грн | {GetWeight():0.###} кг");

            foreach (var c in children)
                sb.AppendLine(c.Display(indent + 1));

            return sb.ToString().TrimEnd();
        }

        public override string ToString() => name;
    }
}
