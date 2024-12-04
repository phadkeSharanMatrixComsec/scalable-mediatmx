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
        private readonly IPrometheusService _prometheusService;

        #endregion

        #region Ctor

        public DeviceLiveViewController(IDeviceService _deviceService, IMediamtxService mediamtxService, IPrometheusService prometheusService)
        {
            deviceService = _deviceService;
            _mediamtxService = mediamtxService;
            _prometheusService = prometheusService;
        }

        #endregion


        #region Actions

        [HttpGet("start")]
        public IActionResult StartLiveView([FromQuery] string? rtspURL)
        {
            DataModel<string> response = new DataModel<string>() { Data = string.Empty };

            try
            {
                if (!string.IsNullOrEmpty(rtspURL))
                {
                    // To DO
                    response.Data = "http://192.168.27.79:8889/cam1/";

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
            }
            catch (Exception)
            {
                response.Status = HttpStatusCode.BadRequest;
                response.Message = "Invalid data.";
                return BadRequest(response);
            }
        }

        [HttpGet("path")]
        public async Task<IActionResult> AddStream(string name, string source)
        {
            var result = await _mediamtxService.AddPathAsync(name, source, "username", "password");
            return result ? Ok() : BadRequest();
        }

        [HttpDelete("path")]
        public async Task<IActionResult> DeletePath(string name)
        {
            var result = await _mediamtxService.RemovePathAsync(name);
            return result ? Ok() : BadRequest();
        }

        [HttpGet("prom")]
        public async Task<string> Query(string query)
        {
            return await _prometheusService.QueryAsync(query);
        }

        #endregion
    }

}
