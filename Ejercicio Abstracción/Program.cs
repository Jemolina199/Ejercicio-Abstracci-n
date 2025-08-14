class Program
{
    static void Main(string[] args)
    {
        Gerente gerente = new Gerente
        {
            Nombre = "Ana López",
            ID = 101,
            SalarioBase = 5000,
            BonoAnual = 12000
        };

        Desarrollador desarrollador = new Desarrollador
        {
            Nombre = "Carlos Méndez",
            ID = 102,
            SalarioBase = 4000,
            LenguajePrincipal = "C#"
        };

        Contador contador = new Contador
        {
            Nombre = "Lucía Torres",
            ID = 103,
            SalarioBase = 3500,
            HorasExtras = 50,
            PagoPorHoraExtra = 25
        };

        List<Empleado> empleados = new List<Empleado> { gerente, desarrollador, contador };

        foreach (var empleado in empleados)
        {
            empleado.MostrarInformacion();
            Console.WriteLine($"Salario Anual: {empleado.CalcularSalarioAnual():C}\n");
        }
    }
}