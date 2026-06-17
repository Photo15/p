using Google.Cloud.Firestore;

namespace TaxiConnectAssociation.Models
{
    [FirestoreData]
    public class Passenger
    {
        public string? Id { get; set; }

        [FirestoreProperty] public string FullName { get; set; } = "";
        [FirestoreProperty] public string Phone { get; set; } = "";
        [FirestoreProperty] public string City { get; set; } = "";
        [FirestoreProperty] public int TotalTrips { get; set; } = 0;
        [FirestoreProperty] public double LifetimeSpend { get; set; } = 0;
        [FirestoreProperty] public string Status { get; set; } = "Active";
        [FirestoreProperty] public Timestamp CreatedAt { get; set; }
    }
}
