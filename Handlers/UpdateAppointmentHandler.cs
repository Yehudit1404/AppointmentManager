using AppointmentManager.Data;
using AppointmentManager.Models;
using MongoDB.Driver;

namespace AppointmentManager.Handlers
{
    public class UpdateAppointmentHandler
    {
        private readonly MongoDbContext _context;

        public UpdateAppointmentHandler(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(string id, Appointment updatedAppointment)
        {
            var filter = Builders<Appointment>.Filter.Eq(a => a.Id, id);
            var update = Builders<Appointment>.Update
                .Set(a => a.Title, updatedAppointment.Title)
                .Set(a => a.Date, updatedAppointment.Date)
                .Set(a => a.ClientName, updatedAppointment.ClientName)
                .Set(a => a.Description, updatedAppointment.Description);

            var result = await _context.Appointments.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
    }
}
