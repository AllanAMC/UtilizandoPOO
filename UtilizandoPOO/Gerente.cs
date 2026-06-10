using System;
using System.Collections.Generic;
using System.Text;
using UtilizandoPOO;

namespace UtilizandoPOO 
{ 
    internal class Gerente : Empleado
    {
        public string Departamento { get; set; }

        public Gerente(string nombre, double _salario, string departamento) : base(nombre, _salario)
        {
            Departamento = departamento;
        }

        public override double CalcularBonus()
        {
            return (_salario * 20) / 100;
        }

        public override string GenerarReporte()
        {
            return $"Gerente del depto. de {Departamento}";
        }

    }
}