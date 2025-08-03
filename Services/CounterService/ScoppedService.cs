using System;
using System.Diagnostics.Metrics;

namespace NoldanRestAPi.Services.CounterService;

public class ScoppedService
{
    public int Counter;
    public int Increement() => Counter++;
}
