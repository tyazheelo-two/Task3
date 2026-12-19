using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;


namespace task
{
    [ApiController]
    public class MathController : ControllerBase
    {
        [HttpGet("tyazheelo_gmail_com")]
        public string LCM([FromQuery] string x, [FromQuery] string y)
        {
            return (long.TryParse(x, out long xl) && long.TryParse(y, out long yl) && xl > 0 && yl > 0)? MathFunc.LCM(xl, yl).ToString() : "NaN";
        }   
    }
}
