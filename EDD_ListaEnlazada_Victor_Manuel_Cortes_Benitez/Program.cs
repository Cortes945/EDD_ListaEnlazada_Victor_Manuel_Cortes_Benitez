using System;
using System.Diagnostics;
using EDD_ListaEnlazada_Victor_Manuel_Cortes_Benitez;

namespace EDD_ListaEnlazada_Victor_Manuel_Cortes_Benitez
{
    public class Program
    {
        static MiListaEnlazada lista = new MiListaEnlazada();

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("========== LISTA ENLAZADA ==========");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar Lista");
                Console.WriteLine("6. Llenar Aleatoriamente");
                Console.WriteLine("7. Obtener Pares");
                Console.WriteLine("8. Obtener Primos");
                Console.WriteLine("9. Busqueda Secuencial");
                Console.WriteLine("10. Busqueda Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento Burbuja");
                Console.WriteLine("13. Ordenamiento Seleccion");
                Console.WriteLine("14. Ordenamiento Insercion");
                Console.WriteLine("15. Salir");
                Console.WriteLine("====================================");

                opcion = LeerEntero("Seleccione una opcion: ");

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            Agregar();
                            break;

                        case 2:
                            Insertar();
                            break;

                        case 3:
                            Eliminar();
                            break;

                        case 4:
                            Cambiar();
                            break;

                        case 5:
                            Console.WriteLine(lista);
                            break;

                        case 6:
                            Llenar();
                            break;

                        case 7:
                            Console.WriteLine("Numeros pares:");
                            Console.WriteLine(lista.ObtenerPares());
                            break;

                        case 8:
                            Console.WriteLine("Numeros primos:");
                            Console.WriteLine(lista.ObtenerPrimos());
                            break;

                        case 9:
                            BusquedaSecuencial();
                            break;

                        case 10:
                            BusquedaMejorada();
                            break;

                        case 11:
                            BuscarTodos();
                            break;

                        case 12:
                            Ordenar(1);
                            break;

                        case 13:
                            Ordenar(2);
                            break;

                        case 14:
                            Ordenar(3);
                            break;

                        case 15:
                            Console.WriteLine("Saliendo del programa...");
                            break;

                        default:
                            Console.WriteLine("Opcion no valida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                if (opcion != 15)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 15);
        }

        static int LeerEntero(string mensaje)
        {
            int numero;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Ingresa un numero valido: ");
            }

            return numero;
        }

        static void Agregar()
        {
            int dato = LeerEntero("Dato que deseas agregar: ");

            lista.Agregar(dato);

            Console.WriteLine("Dato agregado correctamente.");
        }

        static void Insertar()
        {
            int dato = LeerEntero("Dato que deseas insertar: ");
            int posicion = LeerEntero("Posicion: ");

            lista.Insertar(dato, posicion);

            Console.WriteLine("Dato insertado correctamente.");
        }

        static void Eliminar()
        {
            Console.WriteLine("1. Eliminar por posicion");
            Console.WriteLine("2. Eliminar por valor");

            int tipo = LeerEntero("Selecciona una opcion: ");

            if (tipo == 1)
            {
                int posicion = LeerEntero("Posicion: ");
                lista.Eliminar(posicion);

                Console.WriteLine("Elemento eliminado.");
            }
            else if (tipo == 2)
            {
                int dato = LeerEntero("Valor: ");

                if (lista.EliminarPorValor(dato))
                    Console.WriteLine("Elemento eliminado.");
                else
                    Console.WriteLine("El valor no se encontro.");
            }
            else
            {
                Console.WriteLine("Opcion no valida.");
            }
        }

        static void Cambiar()
        {
            int posicion = LeerEntero("Posicion que deseas modificar: ");
            int dato = LeerEntero("Nuevo valor: ");

            lista.Cambiar(posicion, dato);

            Console.WriteLine("Dato modificado correctamente.");
        }

        static void Llenar()
        {
            int cantidad = LeerEntero("Cantidad de numeros aleatorios: ");

            lista.Llenar(cantidad);

            Console.WriteLine("Lista llenada correctamente.");
            Console.WriteLine("Cantidad de elementos: " + lista.Cantidad);
        }

        static void BusquedaSecuencial()
        {
            int dato = LeerEntero("Numero que deseas buscar: ");

            Stopwatch reloj = Stopwatch.StartNew();

            int posicion = lista.BusquedaSecuencial(dato);

            reloj.Stop();

            if (posicion >= 0)
                Console.WriteLine("Encontrado en la posicion: " + posicion);
            else
                Console.WriteLine("El dato no fue encontrado.");

            MostrarTiempo(reloj);
        }

        static void BusquedaMejorada()
        {
            int dato = LeerEntero("Numero que deseas buscar: ");

            Stopwatch reloj = Stopwatch.StartNew();

            int comparaciones;

            int posicion = lista.BusquedaSecuencialMejorada(
                dato, out comparaciones);

            reloj.Stop();

            if (posicion >= 0)
                Console.WriteLine("Encontrado en la posicion: " + posicion);
            else
                Console.WriteLine("El dato no fue encontrado.");

            Console.WriteLine("Comparaciones: " + comparaciones);

            MostrarTiempo(reloj);
        }

        static void BuscarTodos()
        {
            int dato = LeerEntero("Numero que deseas buscar: ");

            Stopwatch reloj = Stopwatch.StartNew();

            MiListaEnlazada posiciones = lista.BuscarTodos(dato);

            reloj.Stop();

            Console.WriteLine("Posiciones encontradas:");
            Console.WriteLine(posiciones);

            MostrarTiempo(reloj);
        }

        static void Ordenar(int tipo)
        {
            Stopwatch reloj = Stopwatch.StartNew();

            if (tipo == 1)
            {
                lista.OrdenarBurbuja();
                Console.WriteLine("Ordenamiento Burbuja terminado.");
            }
            else if (tipo == 2)
            {
                lista.OrdenarSeleccion();
                Console.WriteLine("Ordenamiento por Seleccion terminado.");
            }
            else
            {
                lista.OrdenarInsercion();
                Console.WriteLine("Ordenamiento por Insercion terminado.");
            }

            reloj.Stop();

            Console.WriteLine("Cantidad de elementos: " + lista.Cantidad);

            MostrarTiempo(reloj);

            Console.WriteLine("Ordenamiento completado.");
        }

        static void MostrarTiempo(Stopwatch reloj)
        {
            double nanosegundos =
                reloj.ElapsedTicks *
                (1000000000.0 / Stopwatch.Frequency);

            Console.WriteLine("\nTiempo de ejecucion:");

            Console.WriteLine("Minutos: " +
                reloj.Elapsed.TotalMinutes.ToString("F6"));

            Console.WriteLine("Segundos: " +
                reloj.Elapsed.TotalSeconds.ToString("F6"));

            Console.WriteLine("Milisegundos: " +
                reloj.Elapsed.TotalMilliseconds.ToString("F6"));

            Console.WriteLine("Nanosegundos aproximados: " +
                nanosegundos.ToString("F0"));
        }
    }
}

