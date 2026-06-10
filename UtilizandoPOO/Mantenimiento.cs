using System;
using System.Collections.Generic;
using System.Text;

namespace UtilizandoPOO
{
    internal class Mantenimiento: Empleado
    {

        public string AreaDeResponsabilidad { get;set;}
        public string Turno {  get;set;}

        public Mantenimiento(string nombre, double _salario, string areaDeResponsabilidad, string turno): base(nombre, _salario)
        {
            AreaDeResponsabilidad = areaDeResponsabilidad;
            Turno = turno;
        }

        public override string GenerarReporte()
        {
            return $"Personal de mantenimiento a cargo del area de {AreaDeResponsabilidad}";
        }

        public override double CalcularBonus()
        {
            return (_salario * 5) / 100;
        }

        public override void MostrarInfo()
        {
            Console.WriteLine("=======================================================");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Salario: {_salario}");
            Console.WriteLine($"Bonus: {CalcularBonus()}");
            Console.WriteLine($"Turno: {Turno}");
            Console.WriteLine($"Reporte: {GenerarReporte()}");
        }
    }
}
