using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureNoteTakingAPI.Data;
using SecureNoteTakingAPI.DTOs;
using SecureNoteTakingAPI.Models;
using System.Security.Claims;

namespace SecureNoteTakingAPI.Controllers
{
    [Route("api/notes")]
    [ApiController]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpPost]
        public async Task<IActionResult> AddNote(NoteDto request)
        {
            var note = new Note
            {
                Title = request.Title,
                Content = request.Content,
                UserId = GetUserId()
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Note added successfully.",
                noteId = note.Id
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            int userId = GetUserId();

            var notes = await _context.Notes
                .Where(n => n.UserId == userId)
                .ToListAsync();

            return Ok(notes);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(
            int id,
            NoteDto request)
        {
            int userId = GetUserId();

            var note = await _context.Notes
                .FirstOrDefaultAsync(n =>
                    n.Id == id &&
                    n.UserId == userId);

            if (note == null)
                return NotFound();

            note.Title = request.Title;
            note.Content = request.Content;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Note updated successfully."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            int userId = GetUserId();

            var note = await _context.Notes
                .FirstOrDefaultAsync(n =>
                    n.Id == id &&
                    n.UserId == userId);

            if (note == null)
                return NotFound();

            _context.Notes.Remove(note);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Note deleted successfully."
            });
        }
    }
}