using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SayHelloController : ControllerBase
    {
        private readonly SayHelloService _sayHelloService ;
        public SayHelloController(SayHelloService sayHelloService)
        {
            _sayHelloService = sayHelloService;
        }
        [HttpGet]
        [Route("GreetUser/{userName}")]
        public string GetGreeting(string userName)
        {

            return _sayHelloService.GetGreeting(userName);
        }
    }
}