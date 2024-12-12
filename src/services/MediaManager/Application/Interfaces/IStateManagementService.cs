using System;

namespace Application.Interfaces;

public interface IStateManagementService
{
    public Task InitializeState();
    public Task<string> AddStream(string rtspUrl);
}
