using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Herencias.Clases
{
    internal class Father : GrandFather
    {
        public int Edad {  get; set; }
        public string Estado { get; set; }
        public string Ubicacion { get; set; }

        public Father(int edad, string estado, string ubi) : base()
        {
        }

    }
}
