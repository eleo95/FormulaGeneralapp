using System.Numerics;
using System;

namespace FormulaGeneralapp.Classes
{
    internal class GeneralEquation
    {
        private double _a;
        private double _b;
        private double _c;

        public double CalculateDeterminant => (_b * _b) - (4 * _a * _c);

        public GeneralEquation(double a, double b, double c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public string Solve()
        {
            var discriminant = CalculateDeterminant;
            if (discriminant == 0)
            {
                double root = -_b / (2 * _a);
                return $"x: {root}";
            }
            else if (discriminant > 0)
            {
                double root1 = (-_b + Math.Sqrt(discriminant)) / (2 * _a);
                double root2 = (-_b - Math.Sqrt(discriminant)) / (2 * _a);
                return $"x1: {root1}, x2: {root2}";
            }
            else
            {


                return "Numero complejos, no soportados (aún).";
            }
        }
    }
}
