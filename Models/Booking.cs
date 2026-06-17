using Google.Cloud.Firestore;

namespace TaxiConnectAssociation.Models
{
    [FirestoreData]
    public class Booking
    {
        public string? Id { get; set; }

        [FirestoreProperty] public string PassengerName { get; set; } = "";
        [FirestoreProperty] public string DriverName { get; set; } = "";
        [FirestoreProperty] public string DriverId { get; set; } = "";
        [FirestoreProperty] public string PassengerId { get; set; } = "";
        [FirestoreProperty] public string Route { get; set; } = "";
        [FirestoreProperty] public double Fare { get; set; } = 0;
        [FirestoreProperty] public string Status { get; set; } = "Pending"; // Pending, In Transit, Completed, Cancelled
        [FirestoreProperty] public Timestamp CreatedAt { get; set; }
    }
}
