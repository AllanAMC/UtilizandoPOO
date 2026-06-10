using UtilizandoPOO;

namespace UtilizandoPOO
{
    internal class Pasante : Empleado
    {
        public Pasante(string nombre, double _salario) : base(nombre, _salario)
        {
        }

        public override double CalcularBonus()
        {
            return 0;
        }

        public override string GenerarReporte()
        {
            return "Pasante en periodo de prueba";
        }
    }
}