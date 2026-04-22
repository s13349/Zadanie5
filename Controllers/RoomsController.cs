using Microsoft.AspNetCore.Mvc;
using Zad5.Models;

namespace Zad5.Controllers;


[ApiController]
[Route("api/[controller]")]
public class RoomsController: ControllerBase
{ 
 
 public static List<Room> _rooms = new List<Room>
 {
  new Room { Id = 1, Name = "A1", BuildingCode = "A", Floor = 1, Capacity = 10, HasProjector = true, IsActive = true },
  new Room { Id = 2, Name = "B1", BuildingCode = "B", Floor = 2, Capacity = 20, HasProjector = true, IsActive = true },
  new Room { Id = 3, Name = "C1", BuildingCode = "C", Floor = 3, Capacity = 30, HasProjector = true, IsActive = true },
  new Room { Id = 4, Name = "A2", BuildingCode = "A", Floor = 1, Capacity = 25, HasProjector = false, IsActive = false }
 };
 
 
 [HttpGet]
 public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
 {
  var query = _rooms.AsEnumerable();

  if (minCapacity.HasValue && minCapacity > 0)
   query = query.Where(x => x.Capacity >= minCapacity.Value);
       
  if (hasProjector.HasValue)
   query = query.Where(x => x.HasProjector == hasProjector.Value);
           
  if (activeOnly.HasValue && activeOnly.Value)
   query = query.Where(x => x.IsActive);

  return Ok(query.ToList());
 }
 
 [HttpGet("{id}")]
 public IActionResult GetRoom(int id) 
 {
  var room = _rooms.FirstOrDefault(x => x.Id == id);
  if (room == null)
  {
   return NotFound();
  } 
  
  return Ok(room);
 }
 
 [HttpGet("building/{buildingCode}")]
 public IActionResult GetRoomsFromBuilding(string buildingCode) 
 {
  var rooms = _rooms.Where(x => x.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase)).ToList();
  if  (rooms.Count == 0){
   return NotFound();
  }
   return Ok(rooms);
 }
 
 
 [HttpPost]
 public IActionResult InsertRoom(Room room) 
 {
  room.Id = _rooms.Any() ? _rooms.Max(x => x.Id) + 1 : 1;
    
  _rooms.Add(room);
  
  return StatusCode(201, room);
 }
 
 [HttpPut("{id}")]
 public IActionResult UpdateRoom(int id, Room updatedRoom) 
 {
  var room = _rooms.FirstOrDefault(x => x.Id == id);
  if (room == null) return NotFound();

  room.Name = updatedRoom.Name;
  room.BuildingCode = updatedRoom.BuildingCode;
  room.Floor = updatedRoom.Floor;
  room.Capacity = updatedRoom.Capacity;
  room.HasProjector = updatedRoom.HasProjector;
  room.IsActive = updatedRoom.IsActive;

  return Ok(room);
 }

 [HttpDelete("{id}")]
 public IActionResult DeleteRoom(int id) 
 {
  var room = _rooms.FirstOrDefault(x => x.Id == id);
  if (room == null)
  {
   return NotFound(); 
  }

 
  bool hasReservations = ReservationsController._reservations.Any(r => r.RoomId == id);
  if (hasReservations)
  {
   return Conflict("Nie można usunąć sali, ponieważ posiada ona powiązane rezerwacje.");
  }
  
  _rooms.Remove(room);
  return NoContent();
 }
    
}