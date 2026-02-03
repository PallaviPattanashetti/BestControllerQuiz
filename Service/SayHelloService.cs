using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class SayHelloService
    {
        public string GetGreeting(string userName)
        {
            return $"Hello, {userName}!";
        }
    }
}