using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.Models;
using PanzioProjekt2026.Services;

namespace PanzioProjekt2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly PanzioDbContext _context;
        private readonly IReviewValidationService _reviewValidationService;
        private readonly IPaginationValidationService _paginationValidationService;

        public ReviewController(
            PanzioDbContext context,
            IReviewValidationService reviewValidationService,
            IPaginationValidationService paginationValidationService)
        {
            _context = context;
            _reviewValidationService = reviewValidationService;
            _paginationValidationService = paginationValidationService;
        }

        // GET: api/Review
        [HttpGet]
        public async Task<ActionResult<PagedResponse<ReviewDto>>> GetReviews(
            [FromQuery] int? guestId,
            [FromQuery] int? rating,
            [FromQuery] ReviewSortBy? sortBy,
            [FromQuery] bool descending = false,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var validationError = _reviewValidationService.ValidateFilters(
                guestId,
                rating,
                sortBy.HasValue ? (int?)sortBy.Value : null);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var paginationError = _paginationValidationService.Validate(page, pageSize);
            if (paginationError != null)
            {
                return BadRequest(paginationError);
            }

            var offset = ((long)page - 1) * pageSize;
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

            var totalCount = await reviews.CountAsync();
            var items = await reviews
                .Skip((int)offset)
                .Take(pageSize)
                .ToListAsync();
            var maxPage = totalCount == 0
                ? 0
                : (int)((totalCount + (long)pageSize - 1) / pageSize);

            return new PagedResponse<ReviewDto>
            {
                CurrentPage = page,
                MaxPage = maxPage,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items.Select(ToReviewDto).ToList()
            };
        }

        // GET: api/Review/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            return ToReviewDto(review);
        }

        // PUT: api/Review/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReview(int id, ReviewUpdateDto request)
        {
            var (statusCode, validationError, review) =
                await _reviewValidationService.ValidateUpdateReviewAsync(id, request);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            if (review == null)
            {
                throw new InvalidOperationException("Review validation succeeded without returning a review.");
            }

            review.Rating = request.Rating;
            review.Comment = request.Comment;
            _context.Entry(review).Property(r => r.Version).OriginalValue = request.Version;
            review.Version = request.Version + 1;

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

                return Conflict("This review was changed by another request. Reload it and retry.");
            }

            return NoContent();
        }

        // POST: api/Review
        [HttpPost]
        public async Task<ActionResult<ReviewDto>> PostReview([FromBody] ReviewCreateDto request)
        {
            var (statusCode, validationError) =
                await _reviewValidationService.ValidateCreateReviewAsync(request);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            var review = new Review
            {
                BookingId = request.BookingId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict("A review already exists for this booking.");
            }


            return CreatedAtAction("GetReview", new { id = review.Id }, ToReviewDto(review));
        }

        // DELETE: api/Review/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var (statusCode, validationError, review) =
                await _reviewValidationService.ValidateReviewDeletionAsync(id);
            if (validationError != null)
            {
                return StatusCode((int)statusCode!.Value, validationError);
            }

            if (review == null)
            {
                throw new InvalidOperationException("Review validation succeeded without returning a review.");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }

        private static ReviewDto ToReviewDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                Version = review.Version,
                BookingId = review.BookingId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }

    public enum ReviewSortBy
    {
        Rating,
        CreatedAt
    }
}
