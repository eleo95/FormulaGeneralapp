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
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public (Complex x1, Complex x2) Solve(GeneralEquation equation)
        {
            var discriminant = equation.CalculateDeterminant;

            Complex x1 = (-equation.b + Complex.Sqrt(discriminant)) / (2 * equation.a);
            Complex x2 = (-equation.b - Complex.Sqrt(discriminant)) / (2 * equation.a);
            return (x1, x2);

        }
    }
}
