namespace Actividad_EcoScooter;

public static class Tarificador
{
    public static decimal CalcularCosto(decimal precioMinuto, int minutos)
    {
        if (minutos >= 60)
        {
            return (decimal)0.9 * (minutos * precioMinuto);
        }
        return precioMinuto * minutos;
    }
}