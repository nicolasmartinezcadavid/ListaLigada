using System;
using System.Collections.Generic;

namespace ListaLigada
{
    public class ListaDoblementeLigada<T> where T : IComparable<T>
    {
        private Nodo<T> cabeza;
        private Nodo<T> cola;
        private int cantidad;

        public ListaDoblementeLigada()
        {
            cabeza = null;
            cola = null;
            cantidad = 0;
        }

        // 1. ADICIONAR (insercion en orden ascendente)
        public void Adicionar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);

            if (cabeza == null)
            {
                cabeza = nuevo;
                cola = nuevo;
                cantidad++;
                return;
            }

            if (dato.CompareTo(cabeza.Dato) <= 0)
            {
                nuevo.Siguiente = cabeza;
                cabeza.Anterior = nuevo;
                cabeza = nuevo;
                cantidad++;
                return;
            }

            if (dato.CompareTo(cola.Dato) >= 0)
            {
                nuevo.Anterior = cola;
                cola.Siguiente = nuevo;
                cola = nuevo;
                cantidad++;
                return;
            }

            Nodo<T> actual = cabeza.Siguiente;
            while (actual != null && dato.CompareTo(actual.Dato) > 0)
            {
                actual = actual.Siguiente;
            }

            Nodo<T> previo = actual.Anterior;
            nuevo.Siguiente = actual;
            nuevo.Anterior = previo;
            previo.Siguiente = nuevo;
            actual.Anterior = nuevo;
            cantidad++;
        }

        // 2. MOSTRAR HACIA ADELANTE
        public void MostrarAdelante()
        {
            if (cabeza == null)
            {
                Console.WriteLine("  La lista esta vacia.");
                return;
            }

            Console.Write("  Adelante: ");
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                Console.Write(actual.Dato);
                if (actual.Siguiente != null) Console.Write(" <-> ");
                actual = actual.Siguiente;
            }
            Console.WriteLine();
        }

        // 3. MOSTRAR HACIA ATRAS
        public void MostrarAtras()
        {
            if (cola == null)
            {
                Console.WriteLine("  La lista esta vacia.");
                return;
            }

            Console.Write("  Atras:    ");
            Nodo<T> actual = cola;
            while (actual != null)
            {
                Console.Write(actual.Dato);
                if (actual.Anterior != null) Console.Write(" <-> ");
                actual = actual.Anterior;
            }
            Console.WriteLine();
        }

        // 4. ORDENAR DESCENDENTEMENTE
        public void OrdenarDescendente()
        {
            if (cabeza == null || cabeza == cola) return;

            Nodo<T> actual = cabeza;
            Nodo<T> temp = null;

            while (actual != null)
            {
                temp = actual.Anterior;
                actual.Anterior = actual.Siguiente;
                actual.Siguiente = temp;
                actual = actual.Anterior;
            }

            temp = cabeza;
            cabeza = cola;
            cola = temp;
        }

        // 5. MOSTRAR MODAS
        public void MostrarModas()
        {
            if (cabeza == null)
            {
                Console.WriteLine("  La lista esta vacia.");
                return;
            }

            Dictionary<T, int> conteo = ContarOcurrencias();

            int maxFrecuencia = 0;
            foreach (var par in conteo)
                if (par.Value > maxFrecuencia) maxFrecuencia = par.Value;

            List<T> modas = new List<T>();
            foreach (var par in conteo)
                if (par.Value == maxFrecuencia) modas.Add(par.Key);

            modas.Sort();

            if (modas.Count == 1)
                Console.WriteLine($"  Moda: {modas[0]} (aparece {maxFrecuencia} vez/veces)");
            else
            {
                Console.Write("  Modas: ");
                for (int i = 0; i < modas.Count; i++)
                {
                    Console.Write(modas[i]);
                    if (i < modas.Count - 1) Console.Write(", ");
                }
                Console.WriteLine($"  (cada una aparece {maxFrecuencia} vez/veces)");
            }
        }

        // 6. MOSTRAR GRAFICO
        public void MostrarGrafico()
        {
            if (cabeza == null)
            {
                Console.WriteLine("  La lista esta vacia.");
                return;
            }

            Dictionary<T, int> conteo = ContarOcurrencias();
            List<T> claves = new List<T>(conteo.Keys);
            claves.Sort();

            Console.WriteLine("\n  Grafico de ocurrencias:");
            Console.WriteLine("  " + new string('-', 30));

            foreach (T clave in claves)
            {
                int ocurrencias = conteo[clave];
                string barras = new string('*', ocurrencias);
                Console.WriteLine($"  {clave,-10} {barras}");
            }

            Console.WriteLine("  " + new string('-', 30));
        }

        // 7. EXISTE
        public bool Existe(T dato)
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.CompareTo(dato) == 0) return true;
                actual = actual.Siguiente;
            }
            return false;
        }

        // 8. ELIMINAR UNA OCURRENCIA
        public bool EliminarUnaOcurrencia(T dato)
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.CompareTo(dato) == 0)
                {
                    EliminarNodo(actual);
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        // 9. ELIMINAR TODAS LAS OCURRENCIAS
        public int EliminarTodasOcurrencias(T dato)
        {
            int eliminados = 0;
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                Nodo<T> siguiente = actual.Siguiente;
                if (actual.Dato.CompareTo(dato) == 0)
                {
                    EliminarNodo(actual);
                    eliminados++;
                }
                actual = siguiente;
            }
            return eliminados;
        }

        // METODOS PRIVADOS AUXILIARES
        private void EliminarNodo(Nodo<T> nodo)
        {
            if (nodo == cabeza && nodo == cola)
            {
                cabeza = null;
                cola = null;
            }
            else if (nodo == cabeza)
            {
                cabeza = cabeza.Siguiente;
                if (cabeza != null) cabeza.Anterior = null;
            }
            else if (nodo == cola)
            {
                cola = cola.Anterior;
                if (cola != null) cola.Siguiente = null;
            }
            else
            {
                nodo.Anterior.Siguiente = nodo.Siguiente;
                nodo.Siguiente.Anterior = nodo.Anterior;
            }
            cantidad--;
        }

        private Dictionary<T, int> ContarOcurrencias()
        {
            Dictionary<T, int> conteo = new Dictionary<T, int>();
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                if (conteo.ContainsKey(actual.Dato))
                    conteo[actual.Dato]++;
                else
                    conteo[actual.Dato] = 1;
                actual = actual.Siguiente;
            }
            return conteo;
        }

        public bool EstaVacia() => cabeza == null;
        public int Cantidad() => cantidad;
    }
}
