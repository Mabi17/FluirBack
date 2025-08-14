using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuthAPI.Models;
using API.Dtos;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController:ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager=userManager;
        }


        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto createRoleDto)
        {
            if(string.IsNullOrEmpty(createRoleDto.RoleName))
            {
                return BadRequest("Role name is required");
            }

            var roleExist = await _roleManager.RoleExistsAsync(createRoleDto.RoleName);

            if(roleExist)
            {
                return BadRequest("Role already exist");
            }

            var roleResult = await _roleManager.CreateAsync(new IdentityRole(createRoleDto.RoleName));

            if(roleResult.Succeeded)
            {
                return Ok(new {message="Role Created successfully"});
            }

            return BadRequest("Role creation failed.");
            
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleResponseDto>>> GetRoles()
        {


            // list of roles with total users in each role 

            // 1. Obtén todos los roles de la base de datos de manera asíncrona
            var roles = await _roleManager.Roles.ToListAsync();

            // 2. Crea una lista para guardar el resultado final
            var roleResponseDtos = new List<RoleResponseDto>();

            // 3. Itera sobre cada rol para obtener la información adicional
            foreach (var role in roles)
            {
                // Obtiene el conteo de usuarios en el rol de manera asíncrona
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);

                // Crea el DTO y agrégalo a la lista
                roleResponseDtos.Add(new RoleResponseDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    TotalUsers = usersInRole.Count
                });
            }

            // Devuelve la lista final

            return Ok(roleResponseDtos);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            // find role by their id

            var role = await _roleManager.FindByIdAsync(id);

            if(role is null)
            {
                return NotFound("Role not found.");
            }

            var result = await _roleManager.DeleteAsync(role);

            if(result.Succeeded)
            {
                return Ok( new {message="Role deleted successfully."});
            }

            return BadRequest("Role deletion failed.");
            
        }


        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole([FromBody] RoleAssignDto roleAssignDto)
        {
            var user = await _userManager.FindByIdAsync(roleAssignDto.UserId);

            if(user is null)
            {
                return NotFound("User not found.");
            }

            var role =await _roleManager.FindByIdAsync(roleAssignDto.RoleId);

            if(role is null)

            {
                return NotFound("Role not found.");
            }

            var result = await _userManager.AddToRoleAsync(user,role.Name!);

            if(result.Succeeded)
            {
                return Ok(new {message="Role assigned successfully"});
            }

            var error = result.Errors.FirstOrDefault();

            return BadRequest(error!.Description);

        }






    }



}