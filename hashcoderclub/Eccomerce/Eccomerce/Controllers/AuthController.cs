using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost]
        public ActionResult Login()
        {
            return Ok("Login endpoint");
        }
        [HttpPost]
        public ActionResult Register()
        {
            return Ok("Register endpoint");
        }
    }
}
