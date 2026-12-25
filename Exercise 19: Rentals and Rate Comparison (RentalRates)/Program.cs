using System;

namespace RentalRates
{
    public delegate int Fare(Trip t);

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Две версии одной поездки");
            Trip trip = new Trip(25, 4);
            Trip draft = trip; 
            draft.Minutes = 40;

            Console.WriteLine($"Исходная: {trip.Minutes} {trip.Km}");
            Console.WriteLine($"Черновик: {draft.Minutes} {draft.Km}");
            Console.WriteLine();

            Console.WriteLine("2. Передача по значению");
            Trip extendedTrip = Extend(trip, 15);
            Console.WriteLine($"После продления на 15 мин: {extendedTrip.Minutes} {extendedTrip.Km}");
            Console.WriteLine($"Исходная поездка: {trip.Minutes} {trip.Km}");
            Console.WriteLine();

            Console.WriteLine("3. Два тарифа");
            Fare currentFare = ByTime;
            Console.WriteLine($"Первая поездка (по времени): {currentFare(trip)} руб.");
            currentFare = ByDistance;
            Console.WriteLine($"Первая поездка (по пути): {currentFare(trip)} руб.\n");

            Trip[] trips = new Trip[]
            {
                new Trip(25, 4),
                new Trip(10, 8),
                new Trip(20, 3),
                new Trip(30, 0)
            };

            Console.WriteLine("Минуты\tКилометры\tПо времени\tПо пути\t\tПримечание");
            foreach (var item in trips)
            {
                int timeCost = ByTime(item);
                int distCost = ByDistance(item);
                string note = timeCost == distCost ? "Одинаково" : "";

                Console.WriteLine($"{item.Minutes}\t{item.Km}\t\t{timeCost}\t\t{distCost}\t\t{note}");
            }
            Console.WriteLine();

            Console.WriteLine("4. Выбор предложения");
            int totalBest = 0;
            int totalBestReversed = 0;

            foreach (var item in trips)
            {
                int bestPrice = Best(item, ByTime, ByDistance);
                int bestPriceRev = Best(item, ByDistance, ByTime);
                
                totalBest += bestPrice;
                totalBestReversed += bestPriceRev;
                Console.Write($"{bestPrice} ");
            }
            Console.WriteLine($"\nСумма лучших цен (ByTime, ByDistance): {totalBest}");
            Console.WriteLine($"Сумма лучших цен (ByDistance, ByTime): {totalBestReversed}");

            int totalTimeOrFixed = 0;
            Console.Write("Сравнение ByTime и Fixed: ");
            foreach (var item in trips)
            {
                int price = Best(item, ByTime, Fixed);
                totalTimeOrFixed += price;
                Console.Write($"{price} ");
            }
            Console.WriteLine($"\nСумма (ByTime и Fixed): {totalTimeOrFixed}");
            Console.WriteLine();

            Console.WriteLine("5. Два получателя");
            Trip notifyTrip = new Trip(25, 4);
            int finalPrice = Best(notifyTrip, ByTime, ByDistance);

            Action<string>? notify = null;
            notify += Manager;
            notify += Log;

            notify?.Invoke($"К оплате {finalPrice}");

            notify -= Log;
            notify?.Invoke("Оплачено");
        }
        static Trip Extend(Trip t, int minutes)
        {
            t.Minutes += minutes;
            return t;
        }

        static int ByTime(Trip t) => t.Minutes * 4;
        static int ByDistance(Trip t) => 50 + t.Km * 10;

        static int Best(Trip t, Fare first, Fare second)
        {
            int price1 = first(t);
            int price2 = second(t);
            return price1 < price2 ? price1 : price2;
        }

        static int Fixed(Trip t) => 75;

        static void Manager(string message) => Console.WriteLine($"Менеджер | {message}");
        static void Log(string message) => Console.WriteLine($"Журнал | {message}");
    }
}
