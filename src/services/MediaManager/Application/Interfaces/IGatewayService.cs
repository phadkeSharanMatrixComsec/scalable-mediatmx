using System;

namespace Application.Interfaces;

public interface IGatewayService
{
    public void AddDestinationToMediamtxRoute(string destinationId, string destinationAddress, string healthAddress, string LoadBalancingPolicy);
}
