using AppointmentManager.Data;
using AppointmentManager.Models;
using AppointmentManager.Queries;
using MongoDB.Driver;

namespace AppointmentManager.Handlers
{
    public class GetAllAppointmentsHandler
    {
        private readonly MongoDbContext _context;

        public GetAllAppointmentsHandler(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> Handle(GetAllAppointmentsQuery query)
        {
            return await _context.Appointments.Find(_ => true).ToListAsync();
        }
    }
}
