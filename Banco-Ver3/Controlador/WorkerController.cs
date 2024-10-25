using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Banco_Ver3.Clases;

namespace Banco_Ver3.Controlador
{
    internal class WorkerController
    {
        bool salir = false;
        int option;

        List<ItWorker> workers = new List<ItWorker>();
        List<Team> teams = new List<Team>();
        List<ItTask> tasks = new List<ItTask>();

        public WorkerController()
        { }

        //Menu
        public void ShowMenu()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("Worker administration");
            Console.WriteLine("1 - Register new IT worker");
            Console.WriteLine("2 - Register new Team");
            Console.WriteLine("3 - Register new Task");
            Console.WriteLine("4 - List all Team names");
            Console.WriteLine("5 - List team members by team name");
            Console.WriteLine("6 - List unassigned tasks");
            Console.WriteLine("7 - List tasks assignments by team name");
            Console.WriteLine("8 - Assign IT worker to a team as manager");
            Console.WriteLine("9 - Assignt IT worker to a team as technician");
            Console.WriteLine("10 - Assign Task to IT worker");
            Console.WriteLine("11 - Unregister IT worker");
            Console.WriteLine("12 - Exit");
            Console.WriteLine("=============================");
        }

        //Switch
        public void Selectmenu()
        {
            salir = false;
            while (salir == false)
            {
                ShowMenu();
                try
                {
                    option = int.Parse(Console.ReadLine());
                    switch (option)
                    {
                        case 1:
                            RegisterItWorker();
                            break;

                        case 2:
                            RegisterNewTeam();
                            break;

                        /*case 3:
                            users[positionUser].Select3();
                            break;

                        case 4:
                            users[positionUser].Select4();
                            break;

                        case 5:
                            users[positionUser].Select5();
                            break;

                        case 6:
                            users[positionUser].Select6();
                            break;*/

                        case 7:
                            salir = true;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.Clear();
                    Console.WriteLine("El dato introducido no es correcto, por favor, introduzcalo de nuevo.");
                }
                Console.Clear();
            }
        }

        public void RegisterItWorker()
        {
            string name;
            string surname;
            DateTime birth;
            DateTime leave;
            int exp;
            bool mas = false;
            List<string> teconologias = new List<string>();
            string nivel = "Junior";

            Console.WriteLine("Introduce el nombre");
            name = Console.ReadLine();

            Console.WriteLine("Introduce el apellido");
            surname = Console.ReadLine();

            Console.WriteLine("Introduce la fecha de nacimiento");
            birth = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Introduce la fecha de partida");
            leave = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Introduce tus años de experiencia");
            exp = int.Parse(Console.ReadLine());

            if (exp <= 1)
                nivel = "Junior";
            if (exp >= 2 && exp <= 4)
                nivel = "Medium";
            if (exp >= 5)
                nivel = "Senior";


            try
            {
                while (mas == false)
                {
                    Console.WriteLine("Introduce el número de la teconología que conozcas, si no hay más, introduce 0:");

                    Console.WriteLine("1 - JavaScript");
                    Console.WriteLine("2 - Php");
                    Console.WriteLine("3 - C#");
                    Console.WriteLine("4 - SQL");
                    switch (int.Parse(Console.ReadLine()))
                    {
                        case 1:
                            teconologias.Add("JavaScript");
                            break;

                        case 2:
                            teconologias.Add("Php");
                            break;

                        case 3:
                            teconologias.Add("C#");
                            break;

                        case 4:
                            teconologias.Add("SQL");
                            break;
                        case 0:
                            mas = true;
                            break;
                    }
                }
                Console.WriteLine("Trabajador creado");
            }
            catch
            {
                Console.WriteLine("Por favor, introduce un dato correcto");
            }

            ItWorker newWorker = new ItWorker(name, surname, birth, leave, exp, teconologias, nivel);
            workers.Add(newWorker);
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void RegisterNewTeam()
        {
            string tName;
            string tWorker;
            Console.WriteLine("Introduce un nombre para el equipo");
            tName = Console.ReadLine();
            Console.WriteLine("Selecciona un trabajador para ser el manager");
            foreach (ItWorker worker in workers)
            {
                Console.WriteLine(worker.Level);
            }
            tWorker = Console.ReadLine(); 
        }

    }
}



