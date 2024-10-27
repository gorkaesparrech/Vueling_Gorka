using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Herencias.Clases
{
    internal class Son : Father
    {
        public string Pais { get; set; }
        protected int NumHermanos { get; set; }
        private int DineroAhorrado { get; set; }
        public Son(string pais, int num, int dineroAhorrado) : base()
        {
            Pais = pais;
        }
    }
}
