using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_genérico_de_gestión_de_datos_estudiantiles
{
    internal class Repositorio<T>
    {
        private T[] items;
        private int count; // número de elementos válidos (no compactamos al eliminar si dejamos nulls)
        public int Capacidad => items.Length;

        public Repositorio(int capacidad)
        {
            if (capacidad <= 0) throw new ArgumentException("Capacidad debe ser mayor que 0.");
            items = new T[capacidad];
            count = 0;
        }

        // Agrega en la primera posición vacía (default(T))
        // Retorna true si se agregó, false si está lleno
        public bool Agregar(T elemento)
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (object.Equals(items[i], default(T)))
                {
                    items[i] = elemento;
                    count++;
                    return true;
                }
            }
            return false; // lleno
        }

        // Elimina dejando default(T) en la posición; devuelve true si índice válido y había elemento
        public bool EliminarPorIndice(int indice)
        {
            if (indice < 0 || indice >= items.Length) return false;
            if (object.Equals(items[indice], default(T))) return false; // ya vacío
            items[indice] = default(T);
            count--;
            return true;
        }

        // Devuelve copia del arreglo (incluye posiciones vacías como default(T))
        public T[] ObtenerArreglo()
        {
            T[] copia = new T[items.Length];
            Array.Copy(items, copia, items.Length);
            return copia;
        }

        // Lista solo elementos válidos (no-default)
        public T[] Listar()
        {
            T[] temp = new T[count];
            int idx = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (!object.Equals(items[i], default(T)))
                {
                    temp[idx++] = items[i];
                }
            }
            return temp;
        }
        public int Count => count;
    }
}
