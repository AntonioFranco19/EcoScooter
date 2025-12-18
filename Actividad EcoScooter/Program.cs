using Actividad_EcoScooter;

namespace actividad_EcoScooter;
    public class Program
    {
        public static void Main(string[] args)
        {
            
            Central ecoScooter = new Central();

            Console.WriteLine("Actividad realizada por Antonio Franco Cegarra");
            Console.WriteLine("======================================");
            Console.WriteLine(
                "Bienvenido al sistema de gestión de movilidad sostenible EcoScooter. A continuación se le muestra un menú con nuestros diferentes servicios.");
            
            bool repetir = true;
            do
            {
                Menu();
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("Debe insertar un valor");
                }
                else
                {
                    switch (input)
                    {
                        case "1":
                            ecoScooter.Registrar();
                            Console.WriteLine("");
                            break;
                        case "2":
                            ecoScooter.VerDisponibles();
                            Console.WriteLine("");
                            break;
                        
                        case "3":
                            try
                            {
                                Console.WriteLine("Bienvenido al sistema de alquiler de patinetes de EcoScooter.");
                                string cod1 = PedirCodigo();
                                Patinete? patineteAAlquilar = ecoScooter.BuscarPatinete(cod1);
                                if (patineteAAlquilar != null)
                                {
                                    patineteAAlquilar.Alquilar();
                                    Console.WriteLine("¡Gracias por usar nuestros servivios!");

                                    break;
                                }

                                Console.WriteLine("No se ha podido alquilar el patinete buscado");
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.Message);
                            }
                            Console.WriteLine("");
    
                            break;
                        
                        case "4":
                            try
                            {
                                string cod2 = PedirCodigo();
                                Patinete? patineteADevolver = ecoScooter.BuscarPatinete(cod2);
                                if (patineteADevolver != null && patineteADevolver.Estado == EstadoPatinete.Ocupado)
                                {
                                    int minutos = PedirMinutos();
                                    bool averia = PreguntarSiAveria();
                                    patineteADevolver.Devolver(minutos, averia);
                                }
                                else
                                {
                                    Console.WriteLine("El patinete no existe");
                                }
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.Message);
                            }
                            Console.WriteLine("");

                            break;
                        
                        case "5":
                            try
                            {
                                bool salir = false;
                                Console.WriteLine("Bienvenido a la gestión de averías de EcoScooter.");
                                    do
                                    {
                                        MenuMantenimiento();
                                        string? input2 = Console.ReadLine();
                                        switch (input2)
                                        {
                                            case "1":
                                                string cod3 = PedirCodigo();
                                                // Console.WriteLine("¿Que desea hacer con el patinete seleccionado?");
                                                Patinete? patineteRoto = ecoScooter.BuscarPatinete(cod3);

                                                if (patineteRoto != null)
                                                {
                                                    patineteRoto.ReportarAveria();
                                                    patineteRoto.EnviarAReparacion();
                                                    Console.WriteLine("");
                                                    break;
                                                } 
                                                Console.WriteLine("No se ha encontrado el patinete");
                                                break;
                                            
                                            case "2":
                                                string cod4 = PedirCodigo();
                                                // Console.WriteLine("¿Que desea hacer con el patinete seleccionado?");
                                                Patinete? patineteRoto2 = ecoScooter.BuscarPatinete(cod4);

                                                if (patineteRoto2 != null)
                                                {
                                                    patineteRoto2.FinalizarReparacion();
                                                    Console.WriteLine("");
                                                    break;
                                                }
                                                Console.WriteLine("No se ha encontrado el patinete");
                                                break;
                                            
                                            case "exit" :
                                                Console.WriteLine("Gracias por usar la gestión de mantenimeinto.");
                                                salir = true;
                                                break;
                                            default:
                                                Console.WriteLine("Comandos no permitidos.");
                                                break;
                                        }
                                    } while (!salir);
                                    Menu();
                                
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.Message);
                            }
                            Console.WriteLine("");

                            break;
                        
                        case "exit":
                            Console.WriteLine("¡Gracias por usar nuestros servicios!");
                            repetir = false;
                            break;
                        
                        default:
                            Console.WriteLine("Comandos no permitidos");
                            break;
                    }
                }

            } while (repetir);
        }

        public static void Menu()
        {
            Console.WriteLine("======= M E N Ú =======");
            Console.WriteLine("1. Registrar patinete.");
            Console.WriteLine("2. Listar patinetes disponibles.");
            Console.WriteLine("3. Alquilar patinete.");
            Console.WriteLine("4. Devolver patinete.");
            Console.WriteLine("5. Mantenimiento de patinetes");
            Console.WriteLine("exit. Salir del programa.");
            Console.WriteLine("=========================");
        }

        public static string PedirCodigo()
        {
            Console.WriteLine("Intoduzca el código de su patinete:");
            string? input = Console.ReadLine();
            if (input == null)
            {
                throw new Exception("Usted debe introducir un código");
            }

            return input;
        }

        public static int PedirMinutos()
        {
            Console.WriteLine("¿Cuántos minutos has usado el patinete? Debe introducir los minutos totales, no puede introducir horas.");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int minutos))
            {
                if (minutos >= 0)
                {
                    return minutos;
                }
                throw new Exception("El valor de los minutos debe ser un número positivo.");
                
            }

            throw new Exception("Formato no válido");
        }

        public static bool PreguntarSiAveria()
        {
            string? input;
            do
            {
                Console.WriteLine("¿Su patinete tiene alguna avería? responda 'si' o 'no'");
                input = Console.ReadLine();
                if (input == "si" || input == "no")
                {
                    break;
                }

                Console.WriteLine("Tiene que escribir 'si' o 'no'");
            } while (true);

            return input == "si";
        }

        public static void MenuMantenimiento()
        {
            Console.WriteLine("=== MENU DE MANTENIMIENTO ===");
            Console.WriteLine("1. Enviar a reparación.");
            Console.WriteLine("2. Finalizar reparación.");
            Console.WriteLine("exit. Salir del menú de mantenimiento");
            Console.WriteLine("=============================");
        }

    }