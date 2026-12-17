using System;
using System.Collections.Generic;

namespace TrpoLab
{
    public class Administrator
    {
        protected List<Passenger> Passengers;
        protected List<Train> Trains;
        protected List<Invoice> Invoices;
        private int nextInvoiceNumber = 1;

        public Administrator()
        {
            Passengers = new List<Passenger>();
            Trains = new List<Train>
            {
                new Train("701Б", "Минск", "20.12.2026", "08:15", 24.50m),
                new Train("731Б", "Минск", "20.12.2026", "14:40", 29.00m),
                new Train("657Б", "Брест", "20.12.2026", "17:20", 38.40m),
                new Train("621Ф", "Гомель", "21.12.2026", "09:10", 34.80m)
            };
            Invoices = new List<Invoice>();
        }

        public void AddPassenger(Passenger passenger)
        {
            Passengers.Add(passenger);
        }

        public void ErasePassenger(int item)
        {
            Passengers.RemoveAt(item - 1);
        }

        public void ClearPassengers()
        {
            Passengers.Clear();
        }

        public int GetPassengerCount()
        {
            return Passengers.Count;
        }

        public Passenger GetPassenger(int item)
        {
            return Passengers[item - 1];
        }

        public void PrintPassengers()
        {
            if (Passengers.Count > 0)
            {
                int index = 1;
                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine("Список зарегистрированных пассажиров:");
                foreach (Passenger passenger in Passengers)
                {
                    Console.WriteLine(index + " | " + passenger.Info());
                    index++;
                }
                Console.WriteLine("------------------------------------------------------------");
            }
            else
            {
                Console.WriteLine("Список пассажиров пуст!");
            }
        }

        public List<Train> FindTrains(TicketRequest request)
        {
            List<Train> result = new List<Train>();
            foreach (Train train in Trains)
            {
                bool stationMatch = string.Equals(
                    train.DestinationStation.Trim(),
                    request.DestinationStation.Trim(),
                    StringComparison.OrdinalIgnoreCase);

                bool dateMatch = string.IsNullOrWhiteSpace(request.TravelDate)
                    || train.DepartureDate.Trim() == request.TravelDate.Trim();

                bool timeMatch = string.IsNullOrWhiteSpace(request.TravelTime)
                    || string.Compare(train.DepartureTime.Trim(), request.TravelTime.Trim(), StringComparison.Ordinal) >= 0;

                if (stationMatch && dateMatch && timeMatch)
                {
                    result.Add(train);
                }
            }
            return result;
        }

        public Invoice CreateInvoice(TicketRequest request, Train selectedTrain)
        {
            Invoice invoice = new Invoice(nextInvoiceNumber, request, selectedTrain);
            nextInvoiceNumber++;
            Invoices.Add(invoice);
            return invoice;
        }

        public void PrintInvoices()
        {
            if (Invoices.Count > 0)
            {
                foreach (Invoice invoice in Invoices)
                {
                    invoice.Print();
                }
            }
            else
            {
                Console.WriteLine("Счета ещё не оформлялись!");
            }
        }
    }
}
