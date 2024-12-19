using System;

namespace Application.Interfaces;

public interface IFailoverService
{
    public Task HandleFailover(string failedDestinationId);
}
