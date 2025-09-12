using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.DTOs.ReviewDTos;
using ShopEase.Application.Interfaces;
using ShopEase.Domain.Entities;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly ICurrentCustomerService _currentCustomerService;
        private readonly IMapper _mapper;

        public ReviewsController(IReviewService reviewService, ICurrentCustomerService currentCustomerService, IMapper mapper)
        {
            _reviewService = reviewService;
            _currentCustomerService = currentCustomerService;
            _mapper = mapper;
        }




        /// <summary>
        /// get all reviews for a product with pagination
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> GetReviews(int productId, int page = 1, int pageSize = 10)
        {
            var reviews = await _reviewService.GetProductReviewsAsync(productId, page, pageSize);
            return Ok(reviews);
        }


        /// <summary>
        /// get a specific review by id for a product
        /// </summary>
        [HttpGet("{reviewId}")]
        public async Task<IActionResult> GetReview(int productId, int reviewId)
        {
            var review = await _reviewService.GetReviewAsync(reviewId);
            if (review == null || review.ProductId != productId)
                return NotFound();

            return Ok(review);
        }


        /// <summary>
        /// create a new review for a product
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateReview(int productId, [FromBody] CreateReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
                var reviewEntity = _mapper.Map<Review>(dto);
                reviewEntity.CustomerId = customerId;
                reviewEntity.ProductId = productId;
                reviewEntity.CreatedAt = DateTime.UtcNow;

                var createdReview = await _reviewService.CreateReviewAsync(productId, customerId, reviewEntity);
                var createdDto = _mapper.Map<ReviewDto>(createdReview);

                return CreatedAtAction(nameof(GetReview),
                    new { productId, reviewId = createdDto.ReviewId },
                    createdDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// update an existing review for a product
        /// </summary>
        [HttpPut("{reviewId}")]
        [Authorize]
        public async Task<IActionResult> UpdateReview(int productId, int reviewId, [FromBody] UpdateReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
                var reviewEntity = _mapper.Map<Review>(dto);

                var updatedReview = await _reviewService.UpdateReviewAsync(reviewId, customerId, reviewEntity);

                if (updatedReview.ProductId != productId)
                    return BadRequest(new { message = "Review does not belong to this product." });

                var updatedDto = _mapper.Map<ReviewDto>(updatedReview);
                return Ok(updatedDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Review not found." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }


        /// <summary>
        /// delete a review for a product
        /// </summary>
        [HttpDelete("{reviewId}")]
        [Authorize]
        public async Task<IActionResult> DeleteReview(int productId, int reviewId)
        {
            try
            {
                var customerId = await _currentCustomerService.GetCurrentCustomerIdAsync();
                await _reviewService.DeleteReviewAsync(reviewId, customerId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }
    }
}
