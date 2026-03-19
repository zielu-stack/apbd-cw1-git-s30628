class Program
{
    static void Main()
    { 
        while (true)
        {
            try
            {
                Console.Write("Podaj pierwszą liczbę: ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.Write("Podaj drugą liczbę: ");
                double b = Convert.ToDouble(Console.ReadLine());

                double wynik = a + b;
                Console.WriteLine($"Wynik: {wynik}");
            }
            catch
            {
                Console.WriteLine("Błąd danych");
            }

            Console.WriteLine("Kontynuować? (t/n): ");
            string wybor = Console.ReadLine();
            if (wybor != "t")
                break;
            Console.WriteLine();
        }
    }
}