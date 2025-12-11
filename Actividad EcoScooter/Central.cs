namespace Actividad_EcoScooter;

public class Central
{
    private int _idPatinete = 0;
    public List<Patinete>  Patinetes { get; private set; }

    public Central()
    {
        Patinetes = new List<Patinete>();
    }

    public void Registrar(Patinete p)
    {
        try
        {
            Patinete patinete = PedirInformacion();
            
            Patinetes.Add(patinete);
            Console.WriteLine("Registro exitoso");
        }
        catch
        {
            Console.WriteLine("Registro fallido");
        }
    }

    public void VerDisponibles()
    {
        Console.WriteLine("Patinetes disponibles:");
        Console.WriteLine("");
        foreach (var patinete in Patinetes)
        {
            if (patinete.Estado == EstadoPatinete.Libre)
            {
                Console.WriteLine(
                    $"Modelo: {patinete.Modelo}, código:{patinete.Codigo}, Precio por minuto:{patinete.PrecioMinuto}");
            }
        }
    }

    public Patinete BuscarPatinete(string codigo)
    {
        foreach (var patinete in Patinetes)
        {
            if (patinete.Codigo.Equals(codigo))
            {
                return patinete;
            }
        }
        Console.WriteLine("Patinete no encontrado");
        return null;
    }

    public Patinete PedirInformacion()
    {
            Console.WriteLine(
                "Bienvenido al registro de patinetes, para registrar un patinete. deverá rellenar el siguiente formulario:");
            Console.WriteLine("Introduzca su modelo de patinete:");
            string? modelo = Console.ReadLine();
            
            if (modelo == null)
            {
                throw new Exception("Información inválida");
            }

            Console.WriteLine("¿Cuánto cuesta por minuto alquilar su patinete?");
            string? costoPorMinuto = Console.ReadLine();
            if (!decimal.TryParse(costoPorMinuto, out decimal costoDecimal))
            {
                throw new Exception("Información inválida");
            }
            
            Patinete patinete = new Patinete($"A{++_idPatinete:00000}" , modelo, costoDecimal, EstadoPatinete.Libre);
            
            return patinete;
    }
}
