using System.Numerics;
using System;

namespace FormulaGeneralapp.Classes
{
    public class GeneralEquation
    {
        public readonly double a;
        public readonly double b;
        public readonly double c;

        public double CalculateDeterminant => (b * b) - (4 * a * c);

        public GeneralEquation(double a, double b, double c)
        {
            if (a == 0)
            {
                throw new ArgumentException("Constante 'a' no puede ser cero en la ecuación general.");
            }

            this.a = a;
            this.b = b;
            this.c = c;
        }

        public (Complex x1, Complex x2) Solve()
        {
            var discriminant = CalculateDeterminant;

            Complex x1 = (-b + Complex.Sqrt(discriminant)) / (2 * a);
            Complex x2 = (-b - Complex.Sqrt(discriminant)) / (2 * a);
            return (x1, x2);

        }
    }
}
