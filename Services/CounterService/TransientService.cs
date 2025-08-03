using System;

namespace NoldanRestAPi.Services.CounterService;

public class TransientService
{
    public int Counter;
    public int Increement() => Counter++;
    
}
