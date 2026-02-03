using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReverseItController : ControllerBase
    {
      private readonly ReverseItService _reverseItService;
      private ReverseItService reverseItService;
        private object _reverseItServices;

        public ReverseItController(ReverseITService reverseITService)
        {
            _reverseItService = reverseItService;
        }
        [HttpGet]
        [Route("Fetch/number")]
        public string GetSequence(string numbers)
        {
            return _reverseItServices.GetSequence(numbers);
        } 
    }
}