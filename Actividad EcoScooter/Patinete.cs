namespace Actividad_EcoScooter;

public class Patinete
{
    public string Codigo { get; private set; }
    public string Modelo { get; private set; }
    public decimal PrecioMinuto { get; private set; }
    public int NivelBateria { get; private set; }
    public EstadoPatinete Estado { get; private set; }

    public Patinete (string codigo, string modelo, decimal precioMinuto,  EstadoPatinete estado)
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
            throw new Exception("El patinete no está disponible");
        }

        if (NivelBateria <= 20)
        {
            throw new Exception("Batería baja, operación cancelada. Vuelva más tarde cuando el patinete esté cargado.");
        }

        if (Estado == EstadoPatinete.Libre && NivelBateria >= 20)
        {
            Console.WriteLine($"Gracias por confiar en nosotros, se ha alquilado el patín con código {Codigo}");
            Estado = EstadoPatinete.Ocupado;
        } 
    }

    public void Devolver(int minutos, bool tieneAveria)
    {
        if (Estado != EstadoPatinete.Ocupado)
        {
            Console.WriteLine(
                "Ha ocurrido un error, el estado de su patinete es distinto a ocupado. ¡No tendrías que tenerlo alquilado!");
            return;
        }

        NivelBateria -= minutos / 5;
        if (NivelBateria < 0)
        {
            NivelBateria = 0;
        }

        Estado = tieneAveria ? EstadoPatinete.Roto : EstadoPatinete.Libre;

        Console.WriteLine($"Gracias por usar nuestros servicios, el costo del alquiler son {Tarificador.CalcularCosto(PrecioMinuto, minutos):c}");
    }

    public void ReportarAveria()
    {
        if (Estado != EstadoPatinete.Roto)
        {
            Console.WriteLine("Sentimos lo ocurrido, se ha reportado la avería.");
            Estado = EstadoPatinete.Roto;
        }
        else
        {
            Console.WriteLine("Ya se ha reportado la avería en este modelo. Le avisaremos en cuanto esté reparado.");
        }
    }

    public void EnviarAReparacion()
    {
        if (Estado == EstadoPatinete.Roto || Estado == EstadoPatinete.Libre)
        {
            Console.WriteLine("El patinete está reparándose...");
            Estado = EstadoPatinete.Reparación;
        }
        else
        {
            Console.WriteLine("Su patinete no consta que esté averiado, por favor, reporte la avería antes.");
        }
    }

    public void FinalizarReparación()
    {
        if (Estado == EstadoPatinete.Reparación)
        {
            Console.WriteLine("Gracias por confiar en nosotros, aquí tiene su patinete, hemos cargado la batería al 100%");
            Estado = EstadoPatinete.Libre;
            NivelBateria = 100;
        }
        else
        {
            Console.WriteLine("Su patinete está aún reparándose o nos consta que está ya reparado.");
        }
    }

}