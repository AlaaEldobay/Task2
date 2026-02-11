namespace Bouns_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter 1 if you have a car");
            Console.WriteLine("Enter 2 if you have a Motorcycle");
            Console.WriteLine("Enter 3 if you have a Truck");
            int VihcleType = int.Parse(Console.ReadLine());
            Console.WriteLine("How many hours did you park?");
            int parkingHours = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter 0 if you don't have membership ");
            Console.WriteLine("Enter 1 if you  have Silver membership  ");
            Console.WriteLine("Enter 2 if you don't Gold membership ");
            int membershipType = int.Parse(Console.ReadLine());
            int PriceOfHour = 0 ;
            switch (VihcleType)
            {
                 
                case 1 :
                     PriceOfHour = 10;
                    
                    break;
                    case 2 :
                     PriceOfHour = 5;
                    break;
                    case 3 :
                     PriceOfHour = 20;
                    break;             
            }
            double totalPriceHours = 0 ;
            if (parkingHours <= 2 && parkingHours > 0)
            {
                totalPriceHours = parkingHours * PriceOfHour ;                
            }
            else if (parkingHours > 2)
            {
                totalPriceHours = PriceOfHour * 2 ; 
                int moreTwoHours = parkingHours -  2 ;
                totalPriceHours += moreTwoHours * (PriceOfHour * 1.5) ;   
            }
            else
            {
                Console.WriteLine("invalid number of hours ");
            }
            double discount = 0;
            switch (membershipType)
            {
                case 0 :
                    discount = 0.0 ;
                    break;
                case 1:
                    discount = 0.10;
                    break;
                case 2:
                    discount = 0.20;
                    break;
                default:
                    discount = 0.0;
                    break;
            }
            double Cost = totalPriceHours - (totalPriceHours * discount);
            Console.WriteLine($"Total Price without discount : {totalPriceHours}");
            Console.WriteLine($"Total price with discount : {Cost}");


        }
    }
}
