using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormulaGeneralapp.Classes
{
    internal class GeneralEquationSolver
    {
        public GeneralEquationSolver(GeneralEquation equation)
        {
            var discriminant = equation.CalculateDeterminant;

            if (discriminant == 0)
            {
                double root = -equation.b / (2 * equation.a);
                Console.WriteLine($"x: {root}");
            }
            else if (discriminant > 0)
            {
                double root1 = (-equation.b + Math.Sqrt(discriminant)) / (2 * equation.a);
                double root2 = (-equation.b - Math.Sqrt(discriminant)) / (2 * equation.a);
                Console.WriteLine($"x1: {root1}, x2: {root2}");
            }
            else
            {
                Console.WriteLine("Numero complejos, no soportados (aún).");
            }
        }
    }
}
