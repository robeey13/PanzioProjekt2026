using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.Models;

namespace PanzioProjekt2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly PanzioDbContext _context;

        public ReviewController(PanzioDbContext context)
        {
            _context = context;
        }

        // GET: api/Review
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews(
            [FromQuery] int? guestId,
            [FromQuery] int? rating,
            [FromQuery] ReviewSortBy? sortBy,
            [FromQuery] bool descending = false)
        {
            if (guestId.HasValue && guestId.Value <= 0)
            {
                return BadRequest("guestId must be a positive integer.");
            }

            if (rating.HasValue && rating.Value is < 1 or > 5)
            {
                return BadRequest("rating must be between 1 and 5.");
            }

            if (sortBy.HasValue && !Enum.IsDefined(sortBy.Value))
            {
                return BadRequest("Invalid sortBy value. Use Rating or CreatedAt.");
            }

            var reviews = _context.Reviews.AsQueryable();

            if (guestId.HasValue)
            {
                reviews = reviews.Where(review => review.Booking.GuestId == guestId.Value);
            }

            if (rating.HasValue)
            {
                reviews = reviews.Where(review => review.Rating == rating.Value);
            }

            reviews = sortBy switch
            {
                ReviewSortBy.Rating => descending
                    ? reviews.OrderByDescending(review => review.Rating).ThenBy(review => review.Id)
                    : reviews.OrderBy(review => review.Rating).ThenBy(review => review.Id),
                ReviewSortBy.CreatedAt => descending
                    ? reviews.OrderByDescending(review => review.CreatedAt).ThenBy(review => review.Id)
                    : reviews.OrderBy(review => review.CreatedAt).ThenBy(review => review.Id),
                _ => reviews.OrderBy(review => review.Id)
            };

            return await reviews.ToListAsync();
        }

        // GET: api/Review/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Review>> GetReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            return review;
        }

        // PUT: api/Review/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReview(int id, Review review)
        {
            if (id != review.Id)
            {
                return BadRequest();
            }

            _context.Entry(review).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReviewExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Review
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Review>> PostReview(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReview", new { id = review.Id }, review);
        }

        // DELETE: api/Review/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }
    }

    public enum ReviewSortBy
    {
        Rating,
        CreatedAt
    }
}
