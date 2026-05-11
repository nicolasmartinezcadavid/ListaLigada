using System;

namespace ListaLigada
{
    public class Menu
    {
        private ListaDoblementeLigada<string> lista;

        public Menu()
        {
            lista = new ListaDoblementeLigada<string>();
        }

        public void Ejecutar()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int opcion = -1;

            do
            {
                MostrarMenu();
                opcion = LeerOpcion();

                switch (opcion)
                {
                    case 1: OpAdicionar(); break;
                    case 2: OpMostrarAdelante(); break;
                    case 3: OpMostrarAtras(); break;
                    case 4: OpOrdenarDescendente(); break;
                    case 5: OpMostrarModas(); break;
                    case 6: OpMostrarGrafico(); break;
                    case 7: OpExiste(); break;
                    case 8: OpEliminarUna(); break;
                    case 9: OpEliminarTodas(); break;
                    case 0:
                        Console.WriteLine("\n  Hasta luego!\n");
                        break;
                    default:
                        Console.WriteLine("\n  Opcion no valida. Intente de nuevo.\n");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\n  Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        private void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("+======================================+");
            Console.WriteLine("|     LISTA DOBLEMENTE LIGADA (C#)     |");
            Console.WriteLine("+======================================+");
            Console.WriteLine("|  1. Adicionar                        |");
            Console.WriteLine("|  2. Mostrar hacia adelante           |");
            Console.WriteLine("|  3. Mostrar hacia atras              |");
            Console.WriteLine("|  4. Ordenar descendentemente         |");
            Console.WriteLine("|  5. Mostrar la(s) moda(s)            |");
            Console.WriteLine("|  6. Mostrar grafico                  |");
            Console.WriteLine("|  7. Existe                           |");
            Console.WriteLine("|  8. Eliminar una ocurrencia          |");
            Console.WriteLine("|  9. Eliminar todas las ocurrencias   |");
            Console.WriteLine("|  0. Salir                            |");
            Console.WriteLine("+======================================+");
            Console.Write("\n  Seleccione una opcion: ");
        }

        private void OpAdicionar()
        {
            Console.Write("\n  Ingrese el valor a adicionar: ");
            string valor = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                Console.WriteLine("  El valor no puede estar vacio.");
                return;
            }

            lista.Adicionar(valor);
            Console.WriteLine($"  '{valor}' agregado correctamente.");
            Console.Write("  Lista actual -> ");
            lista.MostrarAdelante();
        }

        private void OpMostrarAdelante()
        {
            Console.WriteLine();
            lista.MostrarAdelante();
        }

        private void OpMostrarAtras()
        {
            Console.WriteLine();
            lista.MostrarAtras();
        }

        private void OpOrdenarDescendente()
        {
            if (lista.EstaVacia())
            {
                Console.WriteLine("\n  La lista esta vacia.");
                return;
            }
            lista.OrdenarDescendente();
            Console.WriteLine("\n  Lista ordenada descendentemente.");
            lista.MostrarAdelante();
        }

        private void OpMostrarModas()
        {
            Console.WriteLine();
            lista.MostrarModas();
        }

        private void OpMostrarGrafico()
        {
            lista.MostrarGrafico();
        }

        private void OpExiste()
        {
            Console.Write("\n  Ingrese el valor a buscar: ");
            string valor = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                Console.WriteLine("  El valor no puede estar vacio.");
                return;
            }

            if (lista.Existe(valor))
                Console.WriteLine($"  El elemento '{valor}' SI existe en la lista.");
            else
                Console.WriteLine($"  El elemento '{valor}' NO existe en la lista.");
        }

        private void OpEliminarUna()
        {
            Console.Write("\n  Ingrese el valor a eliminar (primera ocurrencia): ");
            string valor = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                Console.WriteLine("  El valor no puede estar vacio.");
                return;
            }

            if (lista.EliminarUnaOcurrencia(valor))
            {
                Console.WriteLine($"  Primera ocurrencia de '{valor}' eliminada.");
                lista.MostrarAdelante();
            }
            else
                Console.WriteLine($"  '{valor}' no se encontro en la lista.");
        }

        private void OpEliminarTodas()
        {
            Console.Write("\n  Ingrese el valor a eliminar (todas las ocurrencias): ");
            string valor = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                Console.WriteLine("  El valor no puede estar vacio.");
                return;
            }

            int eliminados = lista.EliminarTodasOcurrencias(valor);
            if (eliminados > 0)
            {
                Console.WriteLine($"  {eliminados} ocurrencia(s) de '{valor}' eliminadas.");
                lista.MostrarAdelante();
            }
            else
                Console.WriteLine($"  '{valor}' no se encontro en la lista.");
        }

        private int LeerOpcion()
        {
            if (int.TryParse(Console.ReadLine(), out int opcion))
                return opcion;
            return -1;
        }
    }
}
