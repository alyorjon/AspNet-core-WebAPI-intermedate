using System;

namespace NoldanRestAPi.Services.CounterService;

public class SingletoneSerice
{
    public int counter;

    public int Increement() =>
        counter++;
}
