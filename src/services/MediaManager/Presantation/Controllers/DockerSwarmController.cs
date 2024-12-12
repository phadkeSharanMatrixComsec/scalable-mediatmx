using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presantation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DockerSwarmController : ControllerBase
    {
        private readonly IDockerSwarmService _dockerSwarmService;

        public DockerSwarmController(IDockerSwarmService dockerSwarmService)
        {
            _dockerSwarmService = dockerSwarmService;
        }

        [HttpGet("services")]
        public async Task<IActionResult> GetAllServices()
        {
            var services = await _dockerSwarmService.GetAllServicesAsync();
            return Ok(services);
        }

        [HttpGet("containers")]
        public async Task<IActionResult> GetAllContainers()
        {
            var containers = await _dockerSwarmService.GetAllContainersAsync();
            return Ok(containers);
        }

        [HttpGet("nodes")]
        public async Task<IActionResult> GetAllNodes()
        {
            var nodes = await _dockerSwarmService.GetAllActiveNodesAsync();
            return Ok(nodes);
        }


        [HttpGet("tasks")]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _dockerSwarmService.GetAllTasksAsync();
            return Ok(tasks);
        }


        [HttpGet("service/{serviceId}")]
        public async Task<IActionResult> GetServiceById(string serviceId)
        {
            var service = await _dockerSwarmService.GetServiceByIdAsync(serviceId);
            return Ok(service);
        }
    }
}
