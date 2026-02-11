namespace Switch_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Click 1 to : Add item ");
            Console.WriteLine("Click 2 to : Delete item ");
            Console.WriteLine("Click 3 to : Update item ");
            Console.WriteLine("Click 4 to : Exit ");
            int  userChoise = int.Parse(Console.ReadLine());
            switch(userChoise)
            {
                case 1:
                    Console.WriteLine("Add item");
                    break;
                case 2:
                    Console.WriteLine("Delete item");
                    break;
                case 3:
                    Console.WriteLine("Update item");
                    break;
                case 4:
                    Console.WriteLine("Exit");
                    break;
                default:
                    Console.WriteLine("invalid choice ");
                    break;

            }

        }
    }
}
