namespace TrpoLab
{
    public class TicketRequest
    {
        public Passenger Passenger { get; set; }
        public string DestinationStation { get; set; }
        public string TravelDate { get; set; }
        public string TravelTime { get; set; }

        public TicketRequest(
            Passenger passenger = null,
            string destinationStation = "",
            string travelDate = "",
            string travelTime = "")
        {
            Passenger = passenger;
            DestinationStation = destinationStation;
            TravelDate = travelDate;
            TravelTime = travelTime;
        }

        public string Print()
        {
            return Passenger.Info()
                + " | Станция: " + DestinationStation
                + " | Дата: " + TravelDate
                + " | Время: " + TravelTime;
        }
    }
}
