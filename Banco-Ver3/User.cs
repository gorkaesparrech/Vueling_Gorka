using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3
{
    internal class User
    {
        public string Name {  get; set; }
        public string Pin { get; set; }
        public float Money { get; set; }
        public List<string> Transaction { get; set; } = new List<string>();

        public User(string name, string pins, float money)
        {
            this.Name = name;
            this.Pin = pins;
            this.Money = money;
            Transaction.Add("Income = "+money);
        }

    }
}
