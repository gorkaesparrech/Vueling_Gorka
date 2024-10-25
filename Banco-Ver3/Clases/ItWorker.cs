using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Clases
{
    internal class ItWorker : Worker
    {
        int Id {  get; set; }
        string Name { get; set; }
        string Surname { get; set; }
        DateTime BirthDate { get; set; }
        DateTime LeavingDate { get; set; }
        public int YearsOfExperience { get; set; }
        public List<string> TechKnowledge { get; set; } = new List<string>();
        public string Level { get; set; }

        public ItWorker(string name, string surname, DateTime birth, DateTime leaving, int yearsExp, List<string> techknown, string level) : base(name, surname, birth, leaving)
        {
            {
                YearsOfExperience = yearsExp;
                foreach (var tech in techknown)
                {
                    TechKnowledge.Add(tech);
                }
                Level = level;
            }
        }
        void display()
        {
            Console.WriteLine()
        }
    }
}
