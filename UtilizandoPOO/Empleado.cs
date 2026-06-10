using System;
using System.Collections.Generic;
using System.Text;

namespace UtilizandoPOO
{
    internal abstract class Empleado
    {
        public string Nombre { get; set; }
        protected double _salario;
        private static int cantidadEmpleados = 0;

        public Empleado(string nombre, double salario)
        {
            Nombre = nombre;
            _salario = salario;
            cantidadEmpleados++;
        }

        public abstract double CalcularBonus();

        public abstract string GenerarReporte();

        public virtual void MostrarInfo()
        {
            Console.WriteLine("=======================================================");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Salario: {_salario}");
            Console.WriteLine($"Bonus: {CalcularBonus()}");
            Console.WriteLine($"Reporte: {GenerarReporte()}");
        }

        public static void CantidadTotalEmpleados()
        {
            Console.WriteLine("=======================================================");
            Console.WriteLine($"Actualmente hay un total de {cantidadEmpleados} empleados.");
        }

    }
}