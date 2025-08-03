using System;

namespace NoldanRestAPi.Services.HelloWorld;

public class ServiceA:IServiceA
{

    private IServiceC _serviceC;
    public ServiceA(IServiceC serviceC)
    {
        _serviceC = serviceC;
    }
    public string sayHelloWorldInServiceA()
    {
        return _serviceC.sayHelloWorldC();
    }
}
