namespace Banco_Ver3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserController controller = new UserController();
            bool session = true; //Iniciar programa
            bool iniciarSesion = false; //Iniciar operaciones
            bool exit = false;
            bool exit2 = false;

            while(exit != true)
            {
                iniciarSesion = controller.SessionStart(session);
                if (iniciarSesion)
                {
                    exit2 = false;
                    while (exit2 != true)
                    {
                        exit2 = controller.Selectmenu();
                    }
                }
                exit = controller.ExitSession();
            }

        }
    }
}
