using System;
using System.Collections.Generic;
using System.Text;
using UtilizandoPOO;

namespace UtilizandoPOO
{
    internal class Desarrollador : Empleado
    {
        public string Lenguaje { get; set; }

        public Desarrollador(string nombre, double _salario, string lenguaje) : base(nombre, _salario)
        {
            Lenguaje = lenguaje;
        }

        public override double CalcularBonus()
        {
            return (_salario * 10) / 100;
        }

        public override string GenerarReporte()
        {
            return $"Desarrollador especializado en {Lenguaje}";
        }

    }
}