
using System;

// TRAIN құрылымы
struct TRAIN
{
    public string Destination;
    public int TrainNumber;
    public int TravelTime;
}

class Program
{
    static void Main()
    {
        TRAIN[] trains = new TRAIN[5];

        Console.WriteLine("==================================");
        Console.WriteLine("       TRAIN INFORMATION");
        Console.WriteLine("          4-нұсқа");
        Console.WriteLine("==================================");

        // 1. Бес поезд туралы мәлімет енгізу
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"\n{i + 1}-жазба");

            Console.Write("Баратын пункті: ");
            trains[i].Destination = Console.ReadLine() ?? "";

            int number;

            while (true)
            {
                Console.Write("Поезд нөмірі: ");

                if (int.TryParse(Console.ReadLine(), out number)
                    && number > 0
                    && (i != 0 || number == 112))
                {
                    break;
                }

                if (i == 0)
                {
                    Console.WriteLine(
                        "Бірінші жазба үшін поезд нөмірі 112 болуы керек!");
                }
                else
                {
                    Console.WriteLine("Қате! Оң бүтін сан енгізіңіз.");
                }
            }

            trains[i].TrainNumber = number;

            int time;

            while (true)
            {
                Console.Write("Жүру уақыты (минут): ");

                if (int.TryParse(Console.ReadLine(), out time)
                    && time > 0)
                {
                    break;
                }

                Console.WriteLine("Қате! Оң бүтін сан енгізіңіз.");
            }

            trains[i].TravelTime = time;
        }

        // 2. Bubble Sort арқылы сұрыптау
        for (int i = 0; i < trains.Length - 1; i++)
        {
            for (int j = 0; j < trains.Length - 1 - i; j++)
            {
                if (trains[j].TrainNumber >
                    trains[j + 1].TrainNumber)
                {
                    TRAIN temp = trains[j];
                    trains[j] = trains[j + 1];
                    trains[j + 1] = temp;
                }
            }
        }

        // 3. Сұрыпталған кестені шығару
        Console.WriteLine("\n========== СҰРЫПТАЛҒАН ПОЕЗДАР ==========");

        Console.WriteLine(
            "{0,-5} {1,-20} {2,-15} {3,-15}",
            "№", "Баратын пункті", "Поезд №", "Жүру уақыты");

        Console.WriteLine(new string('-', 60));

        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine(
                "{0,-5} {1,-20} {2,-15} {3,-15}",
                i + 1,
                trains[i].Destination,
                trains[i].TrainNumber,
                trains[i].TravelTime + " мин");
        }

        Console.WriteLine(new string('-', 60));

        // 4. Поезд нөмірі бойынша іздеу
        int searchNumber;

        while (true)
        {
            Console.Write("\nІзделетін поезд нөмірін енгізіңіз: ");

            if (int.TryParse(Console.ReadLine(), out searchNumber))
            {
                break;
            }

            Console.WriteLine("Қате! Бүтін сан енгізіңіз.");
        }

        bool found = false;

        Console.WriteLine("\n========== ІЗДЕУ НӘТИЖЕСІ ==========");

        for (int i = 0; i < trains.Length; i++)
        {
            if (trains[i].TrainNumber == searchNumber)
            {
                Console.WriteLine("Поезд табылды!");
                Console.WriteLine("Баратын пункті: " +
                    trains[i].Destination);
                Console.WriteLine("Поезд нөмірі: " +
                    trains[i].TrainNumber);
                Console.WriteLine("Жүру уақыты: " +
                    trains[i].TravelTime + " минут");

                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Табылмады!");
        }

        Console.WriteLine("\nБағдарлама аяқталды.");
    }
}
