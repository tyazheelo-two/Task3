using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;


namespace task
{
    [ApiController]
    public class MathController : ControllerBase
    {
        [HttpGet("tyazheelo_gmail_com")]
        public string LCM([FromQuery] BigInteger x, [FromQuery] BigInteger y)
        {
            return (ModelState.IsValid &&x > 0 && y > 0)? MathFunc.LCM(x, y).ToString() : "NaN";
        }   
    }
}
