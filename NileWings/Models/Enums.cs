namespace NileWings.Models
{
    public enum CabinClass : byte { Economy = 1, Business = 2 }

    public enum FlightStatus : byte { Scheduled = 1, Boarding, Departed, Arrived, Delayed, Cancelled }

    public enum SeatStatus : byte { Available = 1, Held, Booked, Blocked }

    public enum BookingStatus : byte { Pending = 1, Confirmed, CheckedIn, Completed, Cancelled, Expired }

    public enum TicketStatus : byte { Issued = 1, CheckedIn, Boarded, Cancelled, Refunded, NoShow }

    public enum PassengerType : byte { Adult = 1, Child, Infant }

    public enum PaymentMethod : byte { Card = 1, Fawry, Wallet, Cash }

    public enum PaymentStatus : byte { Pending = 1, Succeeded, Failed, Refunded, PartiallyRefunded }

    public enum PointTxnType : byte { Earn = 1, Redeem, Expire, Refund, Adjust, Bonus }

    public enum TaxType : byte { Percent = 1, Fixed }

    public enum DocumentType : byte { NationalId = 1, Passport }

    public enum Gender : byte { Male = 1, Female }

    public enum AircraftStatus : byte { Active = 1, Maintenance, Retired }
}
