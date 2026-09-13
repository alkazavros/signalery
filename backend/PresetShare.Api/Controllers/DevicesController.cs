using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresetShare.Api.Application.Common.Models;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;

namespace PresetShare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DevicesController : ControllerBase
    {
        private readonly IDeviceService _service;

        public DevicesController(IDeviceService service)
        {
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResponse<DeviceResponse>>> GetDevices(
            [FromQuery] DeviceQueryParameters queryParameters,
            CancellationToken cancellationToken = default)
        {
            var devices = await _service.GetDevicesByQueryParametersAsync(queryParameters, cancellationToken);

            return Ok(devices);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<DeviceResponse>> GetDeviceById(string id, CancellationToken cancellationToken = default)
        {
            var device = await _service.GetDeviceByIdAsync(id, cancellationToken);

            return Ok(device);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<DeviceResponse>> CreateDevice([FromBody] DeviceSaveRequest request, CancellationToken cancellationToken = default)
        {
            var deviceResponse = await _service.CreateDeviceAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetDeviceById),
                new { id = deviceResponse.Id },
                deviceResponse);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<DeviceResponse>> UpdateDevice(
            [FromRoute] string id,
            [FromBody] DeviceSaveRequest request,
            CancellationToken cancellationToken = default)
        {
            var deviceResponse = await _service.UpdateDeviceAsync(id, request, cancellationToken);

            return Ok(deviceResponse);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> DeleteDevice(string id, CancellationToken cancellationToken = default)
        {
            await _service.DeleteDeviceAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
