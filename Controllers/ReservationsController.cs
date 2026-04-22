using Microsoft.AspNetCore.Mvc;
using Zad5.Models;

namespace Zad5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    public static List<Reservation> _reservations = new List<Reservation>
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Nowak", Topic = "Subject 1", Date = new DateTime(2026, 3, 10), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Status = "planed" },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Nowak", Topic = "Subject 2", Date = new DateTime(2026, 4, 10), StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(13, 0, 0), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Nowak", Topic = "Subject 3", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(14, 0, 0), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 2, OrganizerName = "Nowak", Topic = "Subject 4", Date = new DateTime(2026, 6, 10), StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "confirmed" },
        new Reservation { Id = 5, RoomId = 4, OrganizerName = "Nowak", Topic = "Subject 5", Date = new DateTime(2026, 7, 10), StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0), Status = "planed" },
    };

    
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = _reservations.AsEnumerable();

        if (date.HasValue) query = query.Where(x => x.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status)) query = query.Where(x => x.Status == status);
        if (roomId.HasValue) query = query.Where(x => x.RoomId == roomId.Value);

        return Ok(query.ToList());
    }
    
    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var res = _reservations.FirstOrDefault(x => x.Id == id);
        if (res == null) 
            return NotFound();
        return Ok(res);
    }
    
    [HttpPost]
    public IActionResult InsertReservation(Reservation res)
    {
        if (res.EndTime <= res.StartTime)
        {
            return BadRequest("Czas zakończenia musi być późniejszy niż czas rozpoczęcia.");
        }
        
        var room = RoomsController._rooms.FirstOrDefault(r => r.Id == res.RoomId);
        if (room == null) return NotFound("Sala nie istnieje.");
        if (!room.IsActive) return BadRequest("Sala jest nieaktywna.");
        
        bool conflict = _reservations.Any(r => 
            r.RoomId == res.RoomId && 
            r.Date.Date == res.Date.Date && 
            (res.StartTime < r.EndTime && res.EndTime > r.StartTime));

        if (conflict) return Conflict("Sala jest już zajęta w tym terminie.");

        res.Id = _reservations.Any() ? _reservations.Max(x => x.Id) + 1 : 1;
        _reservations.Add(res);
    
        return StatusCode(201, res);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, Reservation updated)
    {
        // 1. Walidacja czasu (to, co Pan zauważył)
        if (updated.EndTime <= updated.StartTime)
        {
            return BadRequest("Czas zakończenia musi być późniejszy niż czas rozpoczęcia.");
        }

        
        var res = _reservations.FirstOrDefault(x => x.Id == id);
        if (res == null) return NotFound();

        
        var room = RoomsController._rooms.FirstOrDefault(r => r.Id == updated.RoomId);
        if (room == null) return NotFound("Sala nie istnieje.");
        if (!room.IsActive) return BadRequest("Sala jest nieaktywna.");

        
        bool isConflict = _reservations.Any(r => 
            r.Id != id && 
            r.RoomId == updated.RoomId && 
            r.Date.Date == updated.Date.Date && 
            (updated.StartTime < r.EndTime && updated.EndTime > r.StartTime));

        if (isConflict) return Conflict("Sala jest już zajęta w tym terminie (409 Conflict).");

       
        res.RoomId = updated.RoomId;
        res.OrganizerName = updated.OrganizerName;
        res.Topic = updated.Topic;
        res.Date = updated.Date;
        res.StartTime = updated.StartTime;
        res.EndTime = updated.EndTime;
        res.Status = updated.Status;

        return Ok(res);
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var res = _reservations.FirstOrDefault(x => x.Id == id);
        if (res == null) return NotFound();

        _reservations.Remove(res);
        return NoContent();
    }
}