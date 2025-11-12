namespace AppointmentManager.Configurations
{
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string AppointmentsCollectionName { get; set; }
    }
}

