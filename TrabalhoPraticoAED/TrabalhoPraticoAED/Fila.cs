using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPraticoAED
{
    internal class Fila<T>
    {
        private Celula<T> primeiro, ultimo;

        public Fila()
        {
            primeiro = new Celula<T>();
            ultimo = primeiro;
        }

        public void Inserir(T x)
        {
            ultimo.Prox = new Celula<T>(x);
            ultimo = ultimo.Prox;
        }

        public T Remover()
        {
            if (primeiro == ultimo)
            {
                throw new Exception("Fila vazia!");
            }

            Celula<T> tmp = primeiro;
            primeiro = primeiro.Prox;
            T elemento = primeiro.Elemento;
            tmp.Prox = null;
            tmp = null;
            return elemento;
        }

        public void Mostrar(StreamWriter arqSaida)
        {
            for (Celula<T> i = primeiro.Prox; i != null; i = i.Prox)
            {
                Console.WriteLine(i.Elemento);
                arqSaida.WriteLine(i.Elemento);
            }
        }
    }
}
