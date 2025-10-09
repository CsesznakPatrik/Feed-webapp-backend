using Azure.Identity;
using FeedBackend.AuthServices;
using FeedBackend.Generator;
using FeedBackend.Modell.RequestModells;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;

namespace FeedBackend.Controller
{
    [ApiController]
    [Route("api")]

    public class LoginController(ILoginService loginService, ITokenGenerator _generator) : ControllerBase
    {
        [HttpPost("[controller]")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async  Task<IActionResult> LoginPost([FromBody] LoginRequest login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var username = login.UserName;
            var password = login.Password;

            try
            {

                var user = await loginService.LoginAsync(username, password);
                var token = _generator.JwtTokenGenerator(user.Id, user.Username);
                return Ok(new { token });
            }
            catch(SqlException ex)
            {
                return StatusCode(500,new { error = "Internal server error: " + ex.Message });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = "Login failed: " + ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {error = "Unexpected error: " + ex.Message });
            }
            
        }
    }
}
