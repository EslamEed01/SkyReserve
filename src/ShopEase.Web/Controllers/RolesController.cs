using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.Abstraction;
using ShopEase.Application.DTOs.Contract.Roles;
using ShopEase.Application.Interfaces;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController(IRoleService roleService) : ControllerBase
    {
        private readonly IRoleService _roleService = roleService;



        /// <summary>
        /// get all roles
        /// </summary>

        [HttpGet("")]
        //[HasPermission(Permissions.GetRoles)]
        public async Task<IActionResult> GetAll([FromQuery] bool includeDisabled, CancellationToken cancellationToken)
        {
            var roles = await _roleService.GetAllAsync(includeDisabled, cancellationToken);

            return Ok(roles);
        }




        /// <summary>
        /// get role by id
        /// </summary>
        [HttpGet("{id}")]
        // [HasPermission(Permissions.GetRoles)]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var result = await _roleService.GetAsync(id);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }



        /// <summary>
        /// add a new role
        /// </summary>

        [HttpPost("")]
        // [HasPermission(Permissions.AddRoles)]
        public async Task<IActionResult> Add([FromBody] RoleRequest request)
        {
            var result = await _roleService.AddAsync(request);

            return result.IsSuccess ? CreatedAtAction(nameof(Get), new { result.Value.Id }, result.Value) : result.ToProblem();
        }



        /// <summary>
        /// update a role
        /// </summary>

        [HttpPut("{id}")]
        // [HasPermission(Permissions.UpdateRoles)]
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] RoleRequest request)
        {
            var result = await _roleService.UpdateAsync(id, request);

            return result.IsSuccess ? NoContent() : result.ToProblem();
        }



        /// <summary>
        /// toggle role status
        /// </summary>

        [HttpPut("{id}/toggle-status")]
        // [HasPermission(Permissions.UpdateRoles)]
        public async Task<IActionResult> ToggleStatus([FromRoute] string id)
        {
            var result = await _roleService.ToggleStatusAsync(id);

            return result.IsSuccess ? NoContent() : result.ToProblem();
        }


    }
}
