using Google.Cloud.Firestore;

namespace TaxiConnectAssociation.Models
{
    [FirestoreData]
    public class Complaint
    {
        public string? Id { get; set; }

        [FirestoreProperty] public string PassengerName { get; set; } = "";
        [FirestoreProperty] public string DriverName { get; set; } = "";
        [FirestoreProperty] public string Route { get; set; } = "";
        [FirestoreProperty] public string Category { get; set; } = ""; // Driver Behaviour, Fare Dispute, Vehicle Condition, Did Not Arrive, etc.
        [FirestoreProperty] public string Description { get; set; } = "";
        [FirestoreProperty] public string Status { get; set; } = "Pending"; // Pending, In Progress, Resolved, Escalated
        [FirestoreProperty] public Timestamp CreatedAt { get; set; }
    }
}
