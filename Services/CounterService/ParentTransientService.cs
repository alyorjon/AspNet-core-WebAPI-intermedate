using System;

namespace NoldanRestAPi.Services.CounterService;

public class ParentTransientService
{
    private readonly TransientService _transientService;
    public ParentTransientService(TransientService transientService)
    {
        _transientService = transientService;
    }
    public int Increement() => _transientService.Increement();

}
