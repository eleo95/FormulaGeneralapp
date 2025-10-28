using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormulaGeneralapp.Classes
{
    internal class EquationSolver
    {
        public (double x1, double x2) SolveGeneralEquation(GeneralEquation equation)
        {
            var discriminant = equation.CalculateDeterminant;

            double x1 = (-equation.b + Math.Sqrt(discriminant)) / (2 * equation.a);
            double x2 = (-equation.b - Math.Sqrt(discriminant)) / (2 * equation.a);
            return (x1, x2);

        }
    }
}
