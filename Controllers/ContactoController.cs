using API.Dtos;
using AuthAPI.Data;
using AuthAPI.DTOs;
using AuthAPI.Models;
using Microsoft.AspNetCore.Mvc;
using RestSharp;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public ContactoController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ContactoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var contacto = new Contacto
            {
                Nombre = dto.Nombre,
                Correo = dto.Correo,
                Telefono = dto.Telefono,
                Compania = dto.Compania,
                Infraestructura = dto.Infraestructura,
                EstadoInfra = dto.EstadoInfra,
                FechaValoracion = dto.FechaValoracion,
                Comentario = dto.Comentario,
                FechaRegistro = DateTime.UtcNow
            };

            _context.Contactos.Add(contacto);
            await _context.SaveChangesAsync();

            string nivel;
            if (!dto.Infraestructura)
            {
                nivel = "Premium";
            }
            else if (dto.EstadoInfra < 8)
            {
                nivel = "Intermedio";
            }
            else
            {
                nivel = "Básico";
            }
            var client = new RestClient("https://send.api.mailtrap.io/api/send");
            var request = new RestRequest("", Method.Post);
            request.AddHeader("Authorization", "Bearer b4394cdf26b10c0aac72507a0aff6e74");
            request.AddHeader("Content-Type", "application/json");

            string jsonBody = $@"
{{
    ""from"": {{
        ""email"": ""hello@demomailtrap.co"",
        ""name"": ""Cotización FLUIR""
    }},
    ""to"": [
        {{
            ""email"": ""maribel_170903@outlook.com""
        }}
    ],
    ""template_uuid"": ""0e6a8387-7c4d-43dc-bd5f-ccb41ceb1372"",
    ""template_variables"": {{
        ""company_info_name"": ""{nivel}""
    }}
}}";

            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
            var response = await client.ExecuteAsync(request);
            Console.WriteLine(response.Content);


            if (response.IsSuccessful)
            {
                return Ok(new AuthResponseDto
                {
                    IsSuccess = true,
                    Message = "Email sent with password reset link. Please check your email."
                });
            }
            else
            {
                return BadRequest(new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = response.Content!.ToString()
                });
            }
        }
    }

}
