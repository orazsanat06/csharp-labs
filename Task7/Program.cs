
using System;
using System.Text;
 
// 7-тапсырма, 2-бөлік: сұрыптау және іздеу
// Нұсқа 4: TRAIN. Сұрыптау: поезд нөмірі бойынша өсу ретімен.
// Іздеу: пернетақтадан енгізілген нөмірге сәйкес поезд туралы ақпарат.
 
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
            string s = Console.ReadLine();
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
 
    // Көпіршікті сұрыптау: бүкіл құрылым ауыстырылады
    static void BubbleSort(Train[] trains)
    {
        for (int i = 0; i < trains.Length - 1; i++)
        {
            for (int j = 0; j < trains.Length - 1 - i; j++)
            {
                if (trains[j].Number > trains[j + 1].Number)
                {
                    Train temp = trains[j];
                    trains[j] = trains[j + 1];
                    trains[j + 1] = temp;
                }
            }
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
            trains[i].Destination = Console.ReadLine();
 
            if (i == 0)
            {
                trains[i].Number = 116; // 100 + 16
                Console.WriteLine("Поезд нөмірі: 116 (жеке жазба)");
            }
            else
            {
                trains[i].Number = ReadInt("Поезд нөмірі: ");
            }
 
            trains[i].DepartureTime = ReadTime("Жүру уақыты (сс:мм): ");
        }
 
        Console.WriteLine("\nСұрыптауға дейін:");
        PrintTable(trains);
 
        BubbleSort(trains);
 
        Console.WriteLine("\nПоезд нөмірі бойынша өсу ретімен сұрыпталған:");
        PrintTable(trains);
 
        int search = ReadInt("\nІздейтін поезд нөмірін енгізіңіз: ");
        bool found = false;
        for (int i = 0; i < trains.Length; i++)
        {
            if (trains[i].Number == search)
            {
                if (!found)
                    Console.WriteLine("Табылған поезд туралы ақпарат:");
                found = true;
                Console.WriteLine($"Баратын пункті: {trains[i].Destination}, нөмірі: {trains[i].Number}, жүру уақыты: {trains[i].DepartureTime}");
            }
        }
 
        if (!found)
            Console.WriteLine("табылмады");
    }
}
 