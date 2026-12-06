
using System;

// TRAIN құрылымын сипаттау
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
        // 5 поезд туралы мәлімет сақтайтын массив
        TRAIN[] trains = new TRAIN[5];

        Console.WriteLine("==================================");
        Console.WriteLine("       TRAIN INFORMATION");
        Console.WriteLine("          4-нұсқа");
        Console.WriteLine("==================================");

        // 5 жазба енгізу
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"\n{i + 1}-жазба");

            // Баратын пунктін енгізу
            Console.Write("Баратын пункті: ");
            trains[i].Destination = Console.ReadLine() ?? "";

            // Поезд нөмірін тексеру
            int number;

            while (true)
            {
                Console.Write("Поезд нөмірі: ");

                if (int.TryParse(Console.ReadLine(), out number)
                    && (i != 0 || number == 112))
                {
                    break;
                }

                if (i == 0)
                {
                    Console.WriteLine(
                        "Қате! Бірінші жазба үшін поезд нөмірі 112 болуы керек!");
                }
                else
                {
                    Console.WriteLine(
                        "Қате! Бүтін сан енгізіңіз.");
                }
            }

            trains[i].TrainNumber = number;

            // Жүру уақытын тексеру
            int time;

            while (true)
            {
                Console.Write("Жүру уақыты (минут): ");

                if (int.TryParse(Console.ReadLine(), out time)
                    && time > 0)
                {
                    break;
                }

                Console.WriteLine(
                    "Қате! Оң бүтін сан енгізіңіз.");
            }

            trains[i].TravelTime = time;
        }

        // Барлық жазбаларды кесте түрінде шығару
        Console.WriteLine("\n========== ПОЕЗДАР КЕСТЕСІ ==========");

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
        Console.WriteLine("\nБағдарлама аяқталды.");
    }
}
