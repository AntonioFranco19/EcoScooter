namespace Actividad_EcoScooter;

public class Central
{
    private int _idPatinete;
    public List<Patinete>  Patinetes { get; private set; }

    public Central()
    {
        Patinetes = new List<Patinete>();
    }

    public void AñadirPatinete(Patinete p)
    {
            
        Patinetes.Add(p);
    }
    public void Registrar()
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
            if ((patinete.Estado == EstadoPatinete.Libre) && (patinete.NivelBateria >= 20))
            {
                Console.WriteLine(
                    $"Modelo: {patinete.Modelo}, código:{patinete.Codigo}, Precio por minuto:{patinete.PrecioMinuto}, Batería: {patinete.NivelBateria}");
            }
        }
    }

    public Patinete? BuscarPatinete(string codigo)
    {
        foreach (var patinete in Patinetes)
        {
            if (patinete.Codigo.Equals(codigo))
            {
                return patinete;
            }
        }

        return null;
    }

    public Patinete PedirInformacion()
    {
            Console.WriteLine(
                "Bienvenido al registro de patinetes, para registrar un patinete. deberá rellenar el siguiente formulario:");
            Console.WriteLine("Introduzca su modelo de patinete:");
            string? modelo = Console.ReadLine();
            
            if (modelo == null)
            {
                throw new Exception("Información inválida");
            }

            Console.WriteLine("¿Cuánto cuesta por minuto alquilar su patinete? Debe introducir un valor decimal separado con coma, si no, el programa devolverá un valor erróneo.");
            string? costoPorMinuto = Console.ReadLine();
            if (!decimal.TryParse(costoPorMinuto, out decimal costoDecimal))
            {
                throw new Exception("Información inválida");
            }

            if (costoDecimal <= 0)
            {
                throw new Exception("No puede introducir un valor negativo.");
            }
            
            Patinete patinete = new Patinete($"A{++_idPatinete:000}" , modelo, costoDecimal, EstadoPatinete.Libre);
            
            return patinete;
    }
}
