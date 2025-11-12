namespace AppointmentManager.Commands
{
    public class CreateAppointmentCommand
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string ClientName { get; set; }
        public string Description { get; set; }
    }
}
