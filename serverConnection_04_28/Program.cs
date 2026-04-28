using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace serverConnection_04_28
{
    public class Program
    {

        static serverConnection connection = new serverConnection("http://127.1.1.1:3000");

        static async Task Main(string[] args)
        {


            bool run = true;
            while (run)
            {
                Console.Clear();
                run = await Everything(run);
                Console.ReadKey();
            }
    
            
        }
        static async Task<bool> Everything(bool run)
        {
            string userInput = GetInput();
            return await DoSomething(userInput, run);
        }
        static async Task<bool> DoSomething(string userInput, bool run)
        {
            switch (userInput)
            {
                case "a":
                    await Register();
                    break;
                case "b":
                    ListFish();
                    break;
                case "exit":
                    return false;
                default:
                    break;
            }
            return run;
        }

        static async Task Register()
        {
            Console.WriteLine("Felh nev: ");
            string username = Console.ReadLine().Trim();
            Console.WriteLine("jelszo: ");
            string password = Console.ReadLine().Trim();
            bool success = await connection.Register(username, password);
            if (success) Console.WriteLine("Sikeres registration!");
            else Console.WriteLine("Gatya (sikertelen registration!)");
        }

        static async Task ListFish()
        {
            List<Fish> halak = await connection.GetFishes();
            halak.ForEach(x => Console.WriteLine(x));
        }
        static string GetInput()
        {
            Console.WriteLine("registration vagy halat (a vagy b): ");
            string userInput = Console.ReadLine().Trim();
            if (userInput != "a" && userInput != "b" && userInput != "exit")
            {
                Console.WriteLine("a vagy b, nem erted?");
                return GetInput();
            }
            return userInput;
        }
    }
}
