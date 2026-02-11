namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int daysAttended = int.Parse(Console.ReadLine());
            if (daysAttended < 10)
            {
                Console.WriteLine("Not Eligible");
            }
            else if (daysAttended > 9 && daysAttended < 20)
            {
                Console.WriteLine("Eligible");
            }
            else
            {
                Console.WriteLine("Excellent Attendance");
            }

        }
    }
}
