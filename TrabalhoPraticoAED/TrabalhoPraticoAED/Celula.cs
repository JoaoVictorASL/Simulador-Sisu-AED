using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPraticoAED
{
    internal class Celula <T>
    {
        private T elemento;
        private Celula<T> prox;
        public Celula(T elemento = default(T))
        {
            this.elemento = elemento;
            this.prox = null;
        }
        public Celula<T> Prox
        {
            get { return prox; }
            set { prox = value; }
        }
        public T Elemento
        {
            get { return elemento; }
            set { elemento = value; }
        }
    }

}
