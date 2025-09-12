using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.Abstraction;
using ShopEase.Application.DTOs.Contract.Users;
using ShopEase.Application.Interfaces;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;





        /// <summary>
        /// get all users
        /// </summary>

        [HttpGet("")]
        //[HasPermission(Permissions.GetUsers)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _userService.GetAllAsync(cancellationToken));
        }



        /// <summary>
        /// get user by id
        /// </summary>

        [HttpGet("{id}")]
        //[HasPermission(Permissions.GetUsers)]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var result = await _userService.GetAsync(id);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }



        /// <summary>
        /// add a new user
        /// </summary>

        [HttpPost("")]
        //[HasPermission(Permissions.AddUsers)]
        public async Task<IActionResult> Add([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
        {
            var result = await _userService.AddAsync(request, cancellationToken);

            return result.IsSuccess ? CreatedAtAction(nameof(Get), new { result.Value.Id }, result.Value) : result.ToProblem();
        }



        /// <summary>
        /// update a user
        /// </summary>

        [HttpPut("{id}")]
        //[HasPermission(Permissions.UpdateUsers)]
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
        {
            var result = await _userService.UpdateAsync(id, request, cancellationToken);
            Console.WriteLine($"Update called with ID: {id}");

            return result.IsSuccess ? NoContent() : result.ToProblem();
        }



        /// <summary>
        /// toggle user status (inactive)
        /// </summary>

        [HttpPut("{id}/toggle-status")]
        // [HasPermission(Permissions.UpdateUsers)]
        public async Task<IActionResult> ToggleStatus([FromRoute] string id)
        {
            var result = await _userService.ToggleStatus(id);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }



        /// <summary>
        /// unlock user
        /// </summary>
        [HttpPut("{id}/unlock")]
        //[HasPermission(Permissions.UpdateUsers)]
        public async Task<IActionResult> Unlock([FromRoute] string id)
        {
            var result = await _userService.Unlock(id);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
