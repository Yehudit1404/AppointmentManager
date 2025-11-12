using AppointmentManager.Commands;
using AppointmentManager.Handlers;
using AppointmentManager.Models;
using AppointmentManager.Queries;
using AppointmentManager.Data;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace AppointmentManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly CreateAppointmentHandler _createHandler;
        private readonly GetAllAppointmentsHandler _getAllHandler;
        private readonly UpdateAppointmentHandler _updateHandler;
        private readonly DeleteAppointmentHandler _deleteHandler;
        private readonly MongoDbContext _context;

        public AppointmentsController(
            CreateAppointmentHandler createHandler,
            GetAllAppointmentsHandler getAllHandler,
            UpdateAppointmentHandler updateHandler,
            DeleteAppointmentHandler deleteHandler,
            MongoDbContext context)
        {
            _createHandler = createHandler;
            _getAllHandler = getAllHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
            _context = context;
        }

        // יצירת פגישה
        [HttpPost]
        public async Task<ActionResult<Appointment>> Create([FromBody] CreateAppointmentCommand command)
        {
            var appointment = await _createHandler.Handle(command);
            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }

        // שליפת כל הפגישות
        [HttpGet]
        public async Task<ActionResult<List<Appointment>>> GetAll()
        {
            var query = new GetAllAppointmentsQuery();
            var result = await _getAllHandler.Handle(query);
            return Ok(result);
        }

        // שליפת פגישה לפי מזהה
        [HttpGet("{id}")]
        public async Task<ActionResult<Appointment>> GetById(string id)
        {
            var appointment = await _context.Appointments.Find(a => a.Id == id).FirstOrDefaultAsync();
            if (appointment == null)
                return NotFound();

            return Ok(appointment);
        }

        // עדכון פגישה
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Appointment updated)
        {
            var success = await _updateHandler.Handle(id, updated);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // מחיקת פגישה
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var success = await _deleteHandler.Handle(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
