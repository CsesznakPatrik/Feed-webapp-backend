using FeedBackend.AuthServices;
using FeedBackend.Modell.RequestModells;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace FeedBackend.Controller
{
    [ApiController]
    [Route("api")]
    public class RegisterController(IRegisterService registerService) : ControllerBase
    {
         private readonly IRegisterService _registerService = registerService;

        [HttpPost("[controller]")]
        public async Task<IActionResult> RegisterPost([FromBody] RegisterRequest reg)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _registerService.RegisterAsync(reg.Email, reg.UserName, reg.Password1, reg.Password2);
                return Ok(new { message = "Registration successful" });
            }
            catch (ValidationException vex)
            {
                return BadRequest(new { message = vex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, new {message =  "Internal server error: " + ex.Message });
            }
            
        }

    }
}

