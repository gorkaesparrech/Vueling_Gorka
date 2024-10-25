using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Clases
{
    internal class Team
    {
        public string Name { get; set; }
        public ItWorker Manager { get; set; }
        public List<ItWorker> Technicians { get; set; }

        public Team()
        {

        }

        public Team(string name, ItWorker manager, List<ItWorker> technicians)
        {
            Name = name;
            Manager = manager;
            Technicians = technicians;
        }


    }
}
