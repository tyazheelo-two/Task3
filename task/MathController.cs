using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;


namespace task
{
    [Route("api/[controller]")]
    [ApiController]
    public class MathController : ControllerBase
    {
        [HttpGet("tyazheelo@gmail.com")]
        public ContentResult LCM([FromQuery] long a, [FromQuery] long b)
        {
            return Content((a <= 0 || b <= 0)? "NaN" : MathFunc.LCM(a, b).ToString(), "text/plain");
        }   
    }
}
