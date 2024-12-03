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

        #endregion

        #region Ctor

        public DeviceLiveViewController(IDeviceService _deviceService)
        {
            deviceService = _deviceService;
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

        #endregion
    }

}
