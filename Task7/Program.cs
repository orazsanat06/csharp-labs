using System;
using System.Text;

// 7-тапсырма, 1-бөлік: құрылым және енгізу/шығару
// Нұсқа 4: TRAIN (баратын пункті, поезд нөмірі, жүру уақыты)

struct Train
{
    public string Destination;
    public int Number;
    public string DepartureTime;
}

class Program
{
    const int Count = 5;

    static int ReadInt(string prompt)
    {
        int value;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Сан енгізіңіз: ");
        return value;
    }

    static string ReadTime(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string s = Console.ReadLine() ?? "";
            if (TimeSpan.TryParseExact(s, @"hh\:mm", null, out _))
                return s;
            Console.Write("Уақытты сс:мм форматында енгізіңіз (мысалы 08:30): ");
        }
    }

    static void PrintTable(Train[] trains)
    {
        Console.WriteLine();
        Console.WriteLine("{0,-4}{1,-20}{2,-14}{3,-12}", "№", "Баратын пункті", "Поезд нөмірі", "Жүру уақыты");
        Console.WriteLine(new string('-', 50));
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine("{0,-4}{1,-20}{2,-14}{3,-12}",
                i + 1, trains[i].Destination, trains[i].Number, trains[i].DepartureTime);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Train[] trains = new Train[Count];

        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"--- {i + 1}-жазба ---");
            Console.Write("Баратын пункті: ");
            trains[i].Destination = Console.ReadLine() ?? "";

            if (i == 0)
            {
                // Жеке жазба: 100 + тізімдегі нөмір (16)
                trains[i].Number = 116;
                Console.WriteLine("Поезд нөмірі: 116 (жеке жазба)");
            }
            else
            {
                trains[i].Number = ReadInt("Поезд нөмірі: ");
            }

            trains[i].DepartureTime = ReadTime("Жүру уақыты (сс:мм): ");
        }

        PrintTable(trains);
    }
}