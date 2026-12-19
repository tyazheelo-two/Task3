using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;


namespace task
{
    [ApiController]
    public class MathController : ControllerBase
    {
        [HttpGet("tyazheelo_gmail_com")]
        public ContentResult LCM([FromQuery] long x, [FromQuery] long y)
        {
            return Content((x <= 0 || y <= 0)? "NaN" : MathFunc.LCM(x, y).ToString(), "text/plain");
        }   
    }
}
