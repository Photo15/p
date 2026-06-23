using Google.Cloud.Firestore;

namespace TaxiConnectAssociation.Models
{
    [FirestoreData]
    public class Driver
    {
        public string? Id { get; set; }

        [FirestoreProperty] public string FullName { get; set; } = "";
        [FirestoreProperty] public string Vehicle { get; set; } = "";
        [FirestoreProperty] public string LicensePlate { get; set; } = "";
        [FirestoreProperty] public string Phone { get; set; } = "";
        [FirestoreProperty] public string Status { get; set; } = "Available"; // Available, Loading, Departed, Arrived, Idle, Inactive
        [FirestoreProperty] public string TaxiRank { get; set; } = "";
        [FirestoreProperty] public string Route { get; set; } = "";
        [FirestoreProperty] public int PassengersOnboard { get; set; } = 0;
        [FirestoreProperty] public string MarshalName { get; set; } = "";
        [FirestoreProperty] public Timestamp? DepartureTime { get; set; }
        [FirestoreProperty] public Timestamp? ArrivalTime { get; set; }
        [FirestoreProperty] public int TotalTripsCompleted { get; set; } = 0;
        [FirestoreProperty] public int TotalPassengersTransported { get; set; } = 0;
        [FirestoreProperty] public double Rating { get; set; } = 5.0;
        [FirestoreProperty] public int TripsToday { get; set; } = 0;
        [FirestoreProperty] public double EarningsToday { get; set; } = 0;
        [FirestoreProperty] public Timestamp CreatedAt { get; set; }
    }
}
