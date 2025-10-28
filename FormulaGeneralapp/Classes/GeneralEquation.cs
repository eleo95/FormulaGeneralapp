using System.Numerics;
using System;

namespace FormulaGeneralapp.Classes
{
    internal class GeneralEquation
    {
        public readonly double a;
        public readonly double b;
        public readonly double c;

        public double CalculateDeterminant => (b * b) - (4 * a * c);

        public GeneralEquation(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
    }
}
