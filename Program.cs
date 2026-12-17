using System;
using System.Collections.Generic;
using System.Text;

namespace TrpoLab
{
    class Program
    {
        static void Pause()
        {
            Console.Write("\r\nНажмите \"Ввод\" для продолжения");
            Console.ReadLine();
        }

        static string ReadNonEmpty(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = (Console.ReadLine() ?? "").Trim();
                if (value.Length == 0)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (value.Length == 0);
            return value;
        }

        static int ReadIntInRange(string prompt, int min, int max)
        {
            int value = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                string tmpStr = Console.ReadLine();
                correctInput = int.TryParse(tmpStr, out value) && value >= min && value <= max;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correctInput);
            return value;
        }

        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Administrator admin = new Administrator();
            byte selectItem = 0;
            string tmpStr = "";
            bool correctInput = false;

            while (selectItem != 6)
            {
                Console.Clear();
                Console.WriteLine("Система \"Железнодорожная касса\"\r\n");

                switch (selectItem)
                {
                    case 0:
                        Console.WriteLine("Выберите действие для совершения операции:");
                        Console.WriteLine("1 - Зарегистрировать пассажира");
                        Console.WriteLine("2 - Оформить заявку, выбрать поезд и получить счёт");
                        Console.WriteLine("3 - Удалить пассажира из списка");
                        Console.WriteLine("4 - Отобразить список пассажиров");
                        Console.WriteLine("5 - Отобразить оформленные счета");
                        Console.WriteLine("6 - Выход");
                        Console.Write("> ");
                        tmpStr = Console.ReadLine();
                        correctInput = byte.TryParse(tmpStr, out selectItem);
                        if (selectItem < 1 || selectItem > 6 || !correctInput)
                        {
                            Console.WriteLine("Ошибка ввода!");
                            Pause();
                            selectItem = 0;
                        }
                        break;

                    case 1:
                        Passenger passenger = new Passenger();
                        passenger.LastName = ReadNonEmpty("Введите фамилию пассажира: ");
                        passenger.FirstName = ReadNonEmpty("Введите имя пассажира: ");
                        passenger.MiddleName = ReadNonEmpty("Введите отчество пассажира: ");
                        passenger.PassportNumber = ReadNonEmpty("Введите серию и номер паспорта: ");
                        admin.AddPassenger(passenger);
                        Console.WriteLine("Пассажир зарегистрирован!");
                        Pause();
                        selectItem = 0;
                        break;

                    case 2:
                        if (admin.GetPassengerCount() == 0)
                        {
                            Console.WriteLine("Сначала зарегистрируйте хотя бы одного пассажира!");
                            Pause();
                            selectItem = 0;
                            break;
                        }

                        admin.PrintPassengers();
                        int passengerIndex = ReadIntInRange(
                            "Выберите номер пассажира: ",
                            1,
                            admin.GetPassengerCount());
                        Passenger selectedPassenger = admin.GetPassenger(passengerIndex);

                        Console.WriteLine("Доступные направления в базе: Минск (20.12.2026), Брест (20.12.2026), Гомель (21.12.2026)");
                        string station = ReadNonEmpty("Введите станцию назначения: ");
                        Console.Write("Введите дату поездки (ДД.ММ.ГГГГ, Enter — любая): ");
                        string travelDate = (Console.ReadLine() ?? "").Trim();
                        Console.Write("Введите желаемое время отправления от (ЧЧ:ММ, Enter — любое): ");
                        string travelTime = (Console.ReadLine() ?? "").Trim();

                        TicketRequest request = new TicketRequest(
                            selectedPassenger,
                            station,
                            travelDate,
                            travelTime);
                        Console.WriteLine("\r\nЗаявка: " + request.Print());

                        List<Train> foundTrains = admin.FindTrains(request);
                        if (foundTrains.Count == 0)
                        {
                            Console.WriteLine("Подходящих поездов не найдено.");
                        }
                        else
                        {
                            Console.WriteLine("\r\nНайденные поезда:");
                            for (int i = 0; i < foundTrains.Count; i++)
                            {
                                Console.WriteLine((i + 1) + " - " + foundTrains[i].Print());
                            }

                            int trainIndex = ReadIntInRange(
                                "Выберите номер поезда: ",
                                1,
                                foundTrains.Count);
                            Invoice invoice = admin.CreateInvoice(request, foundTrains[trainIndex - 1]);
                            Console.WriteLine("\r\nСчёт успешно сформирован!");
                            invoice.Print();
                        }

                        Pause();
                        selectItem = 0;
                        break;

                    case 3:
                        if (admin.GetPassengerCount() > 0)
                        {
                            admin.PrintPassengers();
                            int delItem = ReadIntInRange(
                                "Введите номер пассажира для удаления: ",
                                1,
                                admin.GetPassengerCount());
                            admin.ErasePassenger(delItem);
                            Console.WriteLine("Выбранный пассажир удалён!");
                        }
                        else
                        {
                            Console.WriteLine("Список пассажиров пуст!");
                        }
                        Pause();
                        selectItem = 0;
                        break;

                    case 4:
                        admin.PrintPassengers();
                        Pause();
                        selectItem = 0;
                        break;

                    case 5:
                        admin.PrintInvoices();
                        Pause();
                        selectItem = 0;
                        break;

                    default:
                        selectItem = 0;
                        break;
                }
            }
        }
    }
}
