namespace UtilizandoPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            var empleados = new Empleado[]
                {
                    new Gerente("Ana", 3000, "Sistemas"),
                    new Gerente("Laura", 3500, "Recursos Humanos"),
                    new Gerente("Andrés", 4000, "Finanzas"),
                    new Gerente("Marta", 3800, "Operaciones"),

                    new Desarrollador("Carlos", 3000, "JavaScript"),
                    new Desarrollador("Sofía", 2800, "C#"),
                    new Desarrollador("Diego", 3200, "Python"),
                    new Desarrollador("Elena", 2900, "TypeScript"),

                    new Pasante("Luis", 1200),
                    new Pasante("Camila", 1000),
                    new Pasante("Mateo", 1100),
                    new Pasante("Valeria", 1050),

                    new Mantenimiento("Pedro", 1500, "Electricidad", "Mañana"),
                    new Mantenimiento("Lucía", 1400, "Sistemas de Aire", "Tarde"),
                    new Mantenimiento("Jorge", 1300, "Infraestructura", "Noche")

                };

            foreach (var empleado in empleados)
            {
                empleado.MostrarInfo();
            }

            Empleado.CantidadTotalEmpleados();

        }
    }
}