namespace Banco_Ver3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<User> users = new List<User>();

            User users1 = new User("Federico", "1111", 1000);
            User users2 = new User("Tasio", "1234", 2500);
            User users3 = new User("Raul", "4444", 11);

            users.Add(users1);
            users.Add(users2);
            users.Add(users3);

            bool session = true;
            bool iniciarSesion = false;
            int positionUser = -40;
            int positionPin = -25;

            string selectedUser;
            string selectedPin;

            bool salir = false;
            bool salir2 = false;

            int option;
            string option2;

            float income;
            float outcome;

            int contador;

            while (session)
            {
                try
                {
                    positionUser = -1;
                    positionPin = -2;

                    Console.WriteLine("Introduce el usuario");
                    selectedUser = Console.ReadLine();

                    Console.WriteLine("Introduce el pin");
                    selectedPin = Console.ReadLine();
                    contador = 0;

                    foreach(User u in users)
                    {
                        if (u.Name == selectedUser)
                            positionUser = contador;
                        if (u.Pin == selectedPin)
                            positionPin = contador;
                        contador++;
                    }
                        

                    if (positionPin == positionUser)
                    {
                        iniciarSesion = true;
                    }
                    else
                    {
                        Console.WriteLine("El usuario o la contraseña son incorectos");
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ha habido un error: " + ex);
                }

                Console.Clear();

                if (iniciarSesion)
                {
                    iniciarSesion = false;
                    salir = false;
                    while (salir == false)
                    {
                        salir2 = false;

                        Console.WriteLine("=============================");
                        Console.WriteLine("Banco");
                        Console.WriteLine("1 - Income");
                        Console.WriteLine("2 - Outcome");
                        Console.WriteLine("3 - Mostrar outcome e income");
                        Console.WriteLine("4 - Mostrar income");
                        Console.WriteLine("5 - Mostrar outcome");
                        Console.WriteLine("6 - Mostrar dinero actual");
                        Console.WriteLine("7 - Exit");
                        Console.WriteLine("=============================");

                        try
                        {
                            option = int.Parse(Console.ReadLine());
                            switch (option)
                            {
                                case 1:
                                    Console.WriteLine("Introduce el dinero a tu cuenta");
                                    income = int.Parse(Console.ReadLine());
                                    if (income <= 0)
                                    {
                                        Console.WriteLine("La cantidad que desea introducir es invalida");
                                    }
                                    users[positionUser].Money = users[positionUser].Money + income;
                                    users[positionUser].Transaction.Add("Income = " + income);
                                    break;

                                case 2:
                                    Console.WriteLine("Saca dinero de tu cuenta");
                                    outcome = int.Parse(Console.ReadLine());
                                    if (outcome > users[positionUser].Money || outcome <= 0)
                                        Console.WriteLine("La cantidad que desea sacar no es posible");
                                    else
                                    {
                                        users[positionUser].Money = users[positionUser].Money - outcome;
                                        users[positionUser].Transaction.Add("Outcome = " + outcome);
                                    }
                                    break;

                                case 3:
                                    foreach (string num in users[positionUser].Transaction)
                                    {
                                        Console.WriteLine(num.ToString());
                                    }
                                    break;

                                case 4:
                                    foreach (string num in users[positionUser].Transaction)
                                    {
                                        if (num.StartsWith("I"))
                                        {
                                            Console.WriteLine(num.ToString());
                                        }
                                    }
                                    break;

                                case 5:
                                    foreach (string num in users[positionUser].Transaction)
                                    {
                                        if (num.StartsWith("O"))
                                        {
                                            Console.WriteLine(num.ToString());
                                        }
                                    }
                                    break;

                                case 6:
                                    Console.WriteLine("Dinero total: " + users[positionUser].Money);
                                    break;

                                case 7:
                                    salir = true;
                                    salir2 = true;
                                    break;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.Clear();
                            Console.WriteLine("El dato introducido no es correcto, por favor, introduzcalo de nuevo.");
                        }

                        while (salir2 == false)
                        {
                            Console.WriteLine("Quieres continuar con las operaciones? Si/No");
                            option2 = Console.ReadLine();
                            try
                            {
                                if (option2 == "Si" || option2 == "si")
                                {
                                    salir2 = true;
                                }
                                else if (option2 == "No" || option2 == "no")
                                {
                                    salir2 = true;
                                    salir = true;
                                }
                                else
                                {
                                    Console.WriteLine("");
                                    Console.WriteLine("Por favor, introduce Si o No");
                                }

                            }
                            catch
                            {
                                Console.WriteLine("");
                                Console.WriteLine("Por favor, introduce Si o No");
                            }
                        }
                        Console.Clear();
                        Console.WriteLine("Dinero actual: " + users[positionUser].Money);
                    }
                }
                try
                {
                    Console.WriteLine("1 - Iniciar sesión");
                    Console.WriteLine("2 - Salir");
                    switch (int.Parse(Console.ReadLine()))
                    {
                        case 1:
                            break;
                        case 2:
                            session = false;
                            break;
                    }
                }
                catch
                {
                    Console.WriteLine("No ha introducido el dato correcto, por favor repita");
                }
            }
            Console.WriteLine("Gracias por confiar en nosotros");
        }
    }
}
