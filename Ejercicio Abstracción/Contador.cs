public class Contador : Empleado
{
    public int HorasExtras { get; set; }
    public double PagoPorHoraExtra { get; set; }

    public override double CalcularSalarioAnual()
    {
        return (SalarioBase * 12) + (HorasExtras * PagoPorHoraExtra);
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"Contador: {Nombre}, ID: {ID}, Salario Base: {SalarioBase:C}, Horas Extras: {HorasExtras}, Pago por Hora Extra: {PagoPorHoraExtra:C}");
    }
}