using System.Diagnostics;
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Lib.Enums;
using Lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace Presantation.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class DeviceLiveViewController : Controller
    {

        #region Declaration

        private readonly IDeviceService deviceService;
        private readonly IMediamtxService _mediamtxService;
        // private readonly IPrometheusService _prometheusService;

        private readonly IStateManagementService _stateManagementService;
        #endregion

        #region Ctor

        public DeviceLiveViewController(IDeviceService _deviceService, 
            IMediamtxService mediamtxService, 
            IStateManagementService stateManagementService)
        {
            deviceService = _deviceService;
            _mediamtxService = mediamtxService;
            // _prometheusService = prometheusService;
            _stateManagementService = stateManagementService;
        }

        #endregion


        #region Actions

        [HttpGet("start")]
        public async Task<IActionResult> StartLiveView([FromQuery] string? rtspURL)
        {
            DataModel<string> response = new DataModel<string>() { Data = string.Empty };

            // try
            // {
                if (!string.IsNullOrEmpty(rtspURL))
                {
                    // To DO

                    var liveurl = await _stateManagementService.AddStream(rtspURL.Trim());
                    response.Data = liveurl;

                    if (!string.IsNullOrEmpty(response.Data))
                    {
                        response.Status = HttpStatusCode.OK;
                        response.Message = "Live Streaming started successfully.";
                        return Ok(response);
                    }
                    else
                    {
                        response.Status = HttpStatusCode.ExpectationFailed;
                        response.Message = "Failed to start streaming.";
                        return NotFound(response);
                    }
                }
                else
                {
                    response.Status = HttpStatusCode.NotFound;
                    response.Message = "rtsp url not found.";
                    return NotFound(response);
                }
            // }
            // catch (Exception)
            // {
            //     response.Status = HttpStatusCode.BadRequest;
            //     response.Message = "Invalid data.";
            //     return BadRequest(response);
            // }
        }

        [HttpGet("path")]
        public async Task<IActionResult> AddStream(string name, string source)
        {
            string mediamtxbaseUrl = "http://mediamtx:9997";
            var result = await _mediamtxService.AddPathAsync(name, source, mediamtxbaseUrl);
            return result ? Ok() : BadRequest();
        }

        [HttpDelete("path")]
        public async Task<IActionResult> DeletePath(string name)
        {
            string mediamtxbaseUrl = "http://mediamtx:9997";
            var result = await _mediamtxService.RemovePathAsync(name, mediamtxbaseUrl);
            return result ? Ok() : BadRequest();
        }

        // [HttpGet("prom")]
        // public async Task<string> Query(string query)
        // {
        //     return await _prometheusService.QueryAsync(query);
        // }

        #endregion
    }

}
