using System;

namespace NoldanRestAPi.Services.HelloWorld
{
    
    public class ServiceB:IServiceB
    {
        public IServiceA _serviceA;
        public ServiceB(IServiceA serviceA)
        {
            _serviceA = serviceA;
        }
        
        public string SayHelloWorldB() => _serviceA.sayHelloWorldInServiceA();

    }

}

