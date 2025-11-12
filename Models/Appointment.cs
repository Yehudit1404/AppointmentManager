
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AppointmentManager.Models
{
    public class Appointment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; }

        [BsonElement("date")]
        public DateTime Date { get; set; }

        [BsonElement("clientName")]
        public string ClientName { get; set; }

        [BsonElement("description")]
        public string Description { get; set; }
    }
}
