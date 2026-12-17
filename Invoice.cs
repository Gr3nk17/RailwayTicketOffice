using System;

namespace TrpoLab
{
    public class Invoice
    {
        public int InvoiceNumber { get; set; }
        public TicketRequest Request { get; set; }
        public Train SelectedTrain { get; set; }
        public decimal Amount { get; set; }

        public Invoice(int invoiceNumber, TicketRequest request, Train selectedTrain)
        {
            InvoiceNumber = invoiceNumber;
            Request = request;
            SelectedTrain = selectedTrain;
            Amount = selectedTrain.TicketPrice;
        }

        public void Print()
        {
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("СЧЁТ НА ОПЛАТУ №" + InvoiceNumber);
            Console.WriteLine("Пассажир: " + Request.Passenger.Info());
            Console.WriteLine("Станция назначения: " + Request.DestinationStation);
            Console.WriteLine("Выбранный рейс: " + SelectedTrain.Print());
            Console.WriteLine("К оплате: " + Amount.ToString("0.00") + " BYN");
            Console.WriteLine("------------------------------------------------------------");
        }
    }
}
