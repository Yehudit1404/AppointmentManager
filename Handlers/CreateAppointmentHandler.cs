using AppointmentManager.Commands;
using AppointmentManager.Data;
using AppointmentManager.Models;

namespace AppointmentManager.Handlers
{
    public class CreateAppointmentHandler
    {
        private readonly MongoDbContext _context;

        public CreateAppointmentHandler(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<Appointment> Handle(CreateAppointmentCommand command)
        {
            var appointment = new Appointment
            {
                Title = command.Title,
                Date = command.Date,
                ClientName = command.ClientName,
                Description = command.Description
            };

            await _context.Appointments.InsertOneAsync(appointment);
            return appointment;
        }
    }
}
