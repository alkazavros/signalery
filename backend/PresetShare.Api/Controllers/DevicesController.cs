using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<ActionResult<IReadOnlyCollection<DeviceResponse>>> GetAllDevices(CancellationToken cancellationToken)
        {
            var devices = await _service.GetAllDevicesAsync(cancellationToken);

            return Ok(devices);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<DeviceResponse>> GetDeviceById(string id, CancellationToken cancellationToken)
        {
            var device = await _service.GetDeviceByIdAsync(id, cancellationToken);

            if (device is null) return NotFound();

            return Ok(device);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<DeviceResponse>> CreateDevice([FromBody] DeviceCreateRequest device, CancellationToken cancellationToken)
        {
            var deviceResponse = await _service.CreateDeviceAsync(device, cancellationToken);

            return CreatedAtAction(
                nameof(GetDeviceById),
                new { id = deviceResponse.Id },
                deviceResponse);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<DeviceResponse>> UpdateDevice(
            [FromRoute] string id,
            [FromBody] DeviceUpdateRequest device,
            CancellationToken cancellationToken)
        {
            var deviceResponse = await _service.UpdateDeviceAsync(id, device, cancellationToken);

            if (deviceResponse is null) return NotFound();

            return Ok(deviceResponse);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> DeleteDevice(string id, CancellationToken cancellationToken)
        {
            var isDeleted = await _service.DeleteDeviceAsync(id, cancellationToken);

            if (!isDeleted) return NotFound();

            return NoContent();
        }
    }
}
