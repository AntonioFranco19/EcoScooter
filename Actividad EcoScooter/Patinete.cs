namespace Actividad_EcoScooter;

public class Patinete
{
    public string? Codigo { get; private set; }
    public string? Modelo { get; private set; }
    public decimal PrecioMinuto { get; private set; }
    public int NivelBateria { get; private set; }
    public EstadoPatinete Estado { get; private set; }


    public Patinete (string? codigo, string? modelo, decimal precioMinuto,  EstadoPatinete estado)
    {
        Codigo = codigo;
        Modelo = modelo;
        PrecioMinuto = precioMinuto;
        NivelBateria = 100;
        Estado = estado;
    }

    public void Alquilar()
    {
        if (Estado != EstadoPatinete.Libre)
        {
            Console.WriteLine($"El patinete no está disponible");
        }

        if (NivelBateria <= 20)
        {
            Console.WriteLine("Batería baja, operación cancelada. Vuelva más tarde cuando el patinete esté cargado.");
        }

        if (Estado == EstadoPatinete.Libre && NivelBateria >= 20)
        {
            Console.WriteLine($"Gracias por confiar en nosotros, se ha alquilado el patín con código {Codigo}");
        } 
    }

    public void Devolver(int minutos, bool tieneAveria)
    {
        if (Estado != EstadoPatinete.Ocupado)
        {
            Console.WriteLine(
                "Ha ocurrido un error, el estado de su patinete es distinto a ocupado. ¡No tendrías que tenerlo alquilado!");
        }

        for (int i = minutos; i == 0; i--)
        {
            if (i % 5 == 0) NivelBateria--;
        }

        if (tieneAveria) Estado = EstadoPatinete.Roto;

        Console.WriteLine($"Gracias por usar nuestros servicios, el costo del alquiler son {CalcularCostoAlquiler(minutos):c}");
    }

    public decimal CalcularCostoAlquiler(int minutos)
    {
        return PrecioMinuto * minutos;
    }
}