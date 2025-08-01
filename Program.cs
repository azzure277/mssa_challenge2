namespace mssa_challenge2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int attempts = 0;
            while (attempts < 3)
            {
                Console.WriteLine("User ID: ");
                string userId = Console.ReadLine();
                Console.WriteLine("Password: ");
                string password = Console.ReadLine();

                if (userId == "bgoven" && password == "seaurchin25!")
                {
                    Console.WriteLine("Welcome"); 
                    return;
                }
                attempts++; 
            }
            Console.WriteLine("Rejected.");
        }
    }
}
