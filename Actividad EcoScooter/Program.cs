using Actividad_EcoScooter;

namespace actividad_EcoScooter;
    public class Program
    {
        public static void Main(string[] args)
        {
            int idP = 0;
            Patinete p1 = new Patinete($"B{++idP:00000}","Segway F3 Electric Scooter", (decimal)0.15, EstadoPatinete.Libre);
            Patinete p2 = new Patinete($"B{++idP:00000}","SKukirin G2 Master", (decimal)0.10, EstadoPatinete.Libre);
            Patinete p3 = new Patinete($"B{++idP:00000}","KuKirin — KuKirin G4 (versión 2025)", (decimal)0.183, EstadoPatinete.Libre);

            Central ecoScooter = new Central();
            ecoScooter.AñadirPatinete(p1);
            ecoScooter.AñadirPatinete(p2);
            ecoScooter.AñadirPatinete(p3);

            Console.WriteLine("Actividad realizada por Antonio Franco Cegarra");
            Console.WriteLine("======================================");
            Console.WriteLine(
                "Bienvenido al sistema de gestión de movilidad sostenible EcoScooter. A continuación se le muestra un menú con nuestros diferentes servicios.");
            Menu();
            
            bool repetir = true;
            do
            {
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
                            break;
                        case "2":
                            ecoScooter.VerDisponibles();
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

                            break;
                        
                        case "5":
                            try
                            {
                                Console.WriteLine("Bienvenido a la gestión de averías de EcoScooter.");
                                string cod3 = PedirCodigo();
                                
                                Patinete? patineteRoto = ecoScooter.BuscarPatinete(cod3);
                                bool salir = false;

                                if (patineteRoto != null)
                                {
                                    // bool averia2 = PreguntarSiAveria();
                                    patineteRoto.ReportarAveria();
                                    MenuMantenimiento();
                                    Console.WriteLine("¿Que desea hacer con el patinete seleccionado?");
                                    
                                    do
                                    {
                                        string? input2 = Console.ReadLine();
                                        switch (input2)
                                        {
                                            case "1":
                                                patineteRoto.EnviarAReparacion();
                                                break;
                                            case "2":
                                                patineteRoto.FinalizarReparación();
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
                                    break;

                                }
                                Console.WriteLine("No hemos encontrado el patinete solicitado.");
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.Message);
                            }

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