using System.Numerics;

namespace FormulaGeneralapp.Classes
{
    internal class GeneralEquationSolver
    {
        public (Complex x1, Complex x2) Solve(GeneralEquation equation)
        {
            var discriminant = equation.CalculateDeterminant;

            Complex x1 = (-equation.b + Complex.Sqrt(discriminant)) / (2 * equation.a);
            Complex x2 = (-equation.b - Complex.Sqrt(discriminant)) / (2 * equation.a);
            return (x1, x2);

        }
    }
}
