namespace TrpoLab
{
    public class Passenger
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string PassportNumber { get; set; }

        public Passenger(
            string lastName = "",
            string firstName = "",
            string middleName = "",
            string passportNumber = "")
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            PassportNumber = passportNumber;
        }

        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }

        public string Info()
        {
            return GetFIO() + " (паспорт: " + PassportNumber + ")";
        }
    }
}
