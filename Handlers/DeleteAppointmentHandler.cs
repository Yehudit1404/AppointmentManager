using AppointmentManager.Data;
using MongoDB.Driver;

namespace AppointmentManager.Handlers
{
    public class DeleteAppointmentHandler
    {
        private readonly MongoDbContext _context;

        public DeleteAppointmentHandler(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(string id)
        {
            var result = await _context.Appointments.DeleteOneAsync(a => a.Id == id);
            return result.DeletedCount > 0;
        }
    }
}
