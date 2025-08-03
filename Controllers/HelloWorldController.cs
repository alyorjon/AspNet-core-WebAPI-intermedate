using System;
using Microsoft.AspNetCore.Mvc;
using NoldanRestAPi.Services.HelloWorld;

namespace NoldanRestAPi.Controllers
{
    [ApiController]
    [Route("api/say-hello")]
    
    public class HelloWorldController : ControllerBase
    {
    
    
        private readonly IServiceB _serviceB;
        // private readonly ServiceA _serviceA;
        public HelloWorldController(IServiceB serviceB)
        {
            _serviceB = serviceB;
        }

        [HttpGet]
        public string SayHelloWorld() => _serviceB.SayHelloWorldB();
    
    }

}
