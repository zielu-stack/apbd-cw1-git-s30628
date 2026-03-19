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
                
                Console.Write("Podaj operator (dodawanie lub odejmowanie): ");
                string op = Console.ReadLine();

                double wynik;
                switch (op)
                {
                    case "+":
                        wynik = a + b;
                        break;
                    case "-":
                        wynik = a - b;
                        break;
                    case "*":
                        wynik = a * b;
                        break;
                    case "/":
                        if (b != 0)
                        {
                            wynik = a / b;
                        } else {
                            Console.WriteLine("Dzielenie przez 0!");
                            continue;
                        }
                        break;
                    default:
                        Console.WriteLine($"{op} - nieobsługiwany operator");
                        continue;
                }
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

    static double CalculateAverage(double[] t)
    {
        double sum = 0;
        foreach (double item in t)
            sum += item;
        return sum / t.Length;
    }

	static double CalculateMax(double[] t){
		
	}
}