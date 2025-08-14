public class Desarrollador : Empleado
{
    public string LenguajePrincipal { get; set; }

    public override double CalcularSalarioAnual()
    {
        return SalarioBase * 12;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"Desarrollador: {Nombre}, ID: {ID}, Salario Base: {SalarioBase:C}, Lenguaje Principal: {LenguajePrincipal}");
    }
}