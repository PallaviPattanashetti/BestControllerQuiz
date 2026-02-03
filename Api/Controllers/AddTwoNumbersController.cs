using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddTwoNumbersController : ControllerBase
    {
        private readonly AddTwoNumberService _addTwoNumberServices;
        
public AddTwoNumbersController(AddTwoNumberService addTwoNumberServices)
{
    _addTwoNumberServices = addTwoNumberServices;
}

        [HttpGet]
        [Route("userInput/{userNum1}/{userNum2}")]
        public string GetNumber(int userNum1, int userNum2)
        {
            return _addTwoNumberServices.GetNumber(userNum1, userNum2);
        }


    }
}



