namespace TrpoLab
{
    public class Train
    {
        public string Number { get; set; }
        public string DestinationStation { get; set; }
        public string DepartureDate { get; set; }
        public string DepartureTime { get; set; }
        public decimal TicketPrice { get; set; }

        public Train(
            string number = "",
            string destinationStation = "",
            string departureDate = "",
            string departureTime = "",
            decimal ticketPrice = 0)
        {
            Number = number;
            DestinationStation = destinationStation;
            DepartureDate = departureDate;
            DepartureTime = departureTime;
            TicketPrice = ticketPrice;
        }

        public string Print()
        {
            return "Поезд №" + Number
                + " | До: " + DestinationStation
                + " | " + DepartureDate + " " + DepartureTime
                + " | Цена: " + TicketPrice.ToString("0.00") + " BYN";
        }
    }
}
