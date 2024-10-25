using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Clases
{
    internal class ItTask
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string Technology { get; set; }
        public string Status { get; set; }
        public int IdWorker { get; set; }

        public ItTask(int id, string description, string technology, string status, int idworker)
        {
            Id = id;
            Description = description;
            Technology = technology;
            Status = status;
            IdWorker = idworker;
        }

    }
}
