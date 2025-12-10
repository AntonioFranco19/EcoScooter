namespace Actividad_EcoScooter;

public class Patinete
{
    public string Codigo { get; private set; }
    public string Modelo { get; private set; }
    public decimal PrecioMinuto { get; private set; }
    public int NivelBateria { get; private set; }
    public EstadoPatinete Estado { get; private set; }


    public Patinete (string codigo, string modelo, decimal precioMinuto, int nivelBateria, EstadoPatinete estado)
    {
        // completar
    }
}