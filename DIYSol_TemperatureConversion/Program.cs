namespace DIYSol_TemperatureConversion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 - Celsius to Fahrenheit");
            Console.WriteLine("2 - Fahrenheit to Celsius");
            Console.Write("\nEnter you choice (1 or 2): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter temperature: ");
            double temperature = Convert.ToDouble(Console.ReadLine());
            double result;

            switch (choice)
            {
                case 1:
                    result = Fahrenheit(temperature);
                    Console.WriteLine($"\n{temperature:F1}\u00B0C = {result:F1}\u00B0F");
                    break;
                case 2:
                    result = Celsius(temperature);
                    Console.WriteLine($"\n{temperature:F1}\u00B0F = {result:F1}\u00B0C");
                    break;
                default:
                    Console.WriteLine("\nInvalid input. Please try again.");
                    break;
            }

            Console.ReadKey();
        }

        private static double Fahrenheit(double celsius)
        {
            return 9.0 / 5.0 * celsius + 32;
        }

        private static double Celsius(double fahrenheit)
        {
            return 5.0 / 9.0 * (fahrenheit - 32);
        }
    }
}
