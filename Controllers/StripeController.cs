using AuthAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using AuthAPI.Data;
using AuthAPI.DTOs;
using System.Security.Claims;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StripeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StripeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("create-checkout-session")]
        public IActionResult CreateCheckoutSession([FromBody] ProductoDTO producto)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new()
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(producto.Costo * 100),
                    Currency = "mxn",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = producto.Nombre,
                        Description = producto.Descripcion,
                    },
                },
                Quantity = 1,
            },
        },
                Mode = "payment",
                SuccessUrl = "http://localhost:4200/app/success",
                CancelUrl = "https://localhost:4200/cancel",
            };

            var service = new SessionService();
            var session = service.Create(options);

            if (!string.IsNullOrEmpty(session.Id))
            {     
                var usuarioId = User.FindFirst("nameid")?.Value;

                var contratacion = new ContratacionServicio
                {
                    NombreProducto = producto.Nombre,
                    Monto = producto.Costo,
                    FechaContratacion = DateTime.UtcNow,
                    FechaPago = DateTime.MinValue, 
                    Estatus = 1
                };

                _context.Contrataciones.Add(contratacion);
                _context.SaveChanges();

                // Guardar relación con usuario y producto
                var relacion = new UsuarioProducto
                {
                    UsuarioId = producto.IdUsuario,
                    ProductoId = producto.Id,
                };

                _context.UsuarioProductos.Add(relacion);
                _context.SaveChanges();

                return Ok(new { url = session.Url });
            }

            return BadRequest("No se pudo crear la sesión de Stripe");
        }


        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            var stripeSignature = Request.Headers["Stripe-Signature"].FirstOrDefault();

            const string webhookSecret = ""; 

            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(json, stripeSignature, webhookSecret);
            }
            catch (Exception ex)
            {
                return BadRequest($"Webhook Error: {ex.Message}");
            }

            if (stripeEvent.Type == "checkout.session.completed")
            {
                var session = stripeEvent.Data.Object as Session;

                // Aquí guarda info en DB como contrataciones, etc.
                var contratacion = new ContratacionServicio
                {
                    NombreProducto = "Servicio Premium",
                    Monto = (decimal)(session.AmountTotal / 100.0),
                    FechaContratacion = DateTime.Now,
                    FechaPago = DateTime.Now,
                    Estatus = 1
                };

                _context.Contrataciones.Add(contratacion);
                await _context.SaveChangesAsync();
            }

            return Ok();
        }



    }

}
