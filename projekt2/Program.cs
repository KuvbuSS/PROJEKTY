using System;

class Kalkulator
{
    static void Main()
    {
        Console.WriteLine("Podaj pierwszą liczbę:");
        double liczba1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Podaj drugą liczbę:");
        double liczba2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Wybierz działanie (+, -, *, /):");
        string dzialanie = Console.ReadLine();

        switch (dzialanie)
        {
            case "+":
                Console.WriteLine($"Wynik dodawania: {liczba1 + liczba2}");
                break;

            case "-":
                Console.WriteLine($"Wynik odejmowania: {liczba1 - liczba2}");
                break;

            case "*":
                Console.WriteLine($"Wynik mnożenia: {liczba1 * liczba2}");
                break;

            case "/":
                if (liczba2 != 0)
                {
                    Console.WriteLine($"Wynik dzielenia: {liczba1 / liczba2}");
                }
                else
                {
                    Console.WriteLine("Błąd: Nie można dzielić przez zero.");
                }
                break;

            default:
                Console.WriteLine("Nieprawidłowy wybór działania.");
                break;
        }
    }
}
