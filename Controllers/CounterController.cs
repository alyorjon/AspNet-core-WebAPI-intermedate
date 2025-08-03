using System;
using Microsoft.AspNetCore.Mvc;
using NoldanRestAPi.Services.CounterService;

namespace NoldanRestAPi.Controllers
{
    [ApiController]
    [Route("api/[controller]/")]
    public class CounterController
    {
        private readonly SingletoneSerice _singletonService;
        private readonly ScoppedService _scoppedService;
        private readonly TransientService _transientService;
        private readonly ParentTransientService _parentTransientService;

        public CounterController(
                SingletoneSerice singltoneSerice,
                ScoppedService scoppedService,
                TransientService transientService,
                ParentTransientService parentTransientService)
        {
            _singletonService = singltoneSerice;
            _scoppedService = scoppedService;
            _transientService = transientService;
            _parentTransientService = parentTransientService;
        }

        [HttpGet("singleton-service")]
        public int SingletonCounter() => _singletonService.Increement();

        [HttpGet("scopped-service")]
        public int ScoppedCounter() => _scoppedService.Increement();

        [HttpGet("transient")]
        public int TransientCounter()
        {
            _parentTransientService.Increement();
            return _transientService.Increement();
        }

    }


}
