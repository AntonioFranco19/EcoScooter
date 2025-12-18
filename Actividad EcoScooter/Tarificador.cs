namespace Actividad_EcoScooter;

public static class Tarificador
{
    public static decimal CalcularCosto(decimal precioMinuto, int minutos)
    {
        if (minutos >= 60)
        {
            Console.WriteLine("Se le ha aplicado un descuento del 10% por usar nuestros servicios más de 60 minutos.");
            return (decimal)0.9 * (minutos * precioMinuto);
        }
        return precioMinuto * minutos;
    }
}