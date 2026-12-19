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
            return (BigInteger.TryParse(x, out BigInteger x_new) && BigInteger.TryParse(y, out BigInteger y_new) && x_new> 0 && y_new > 0)? MathFunc.LCM(x_new, y_new).ToString() : "NaN";
        }   
    }
}
