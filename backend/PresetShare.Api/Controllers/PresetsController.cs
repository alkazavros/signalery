using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;

namespace PresetShare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PresetsController : ControllerBase
    {
        private readonly IPresetService _service;

        public PresetsController(IPresetService service)
        {
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyCollection<PresetResponse>>> GetAllPublicPresets(CancellationToken cancellationToken = default)
        {
            var presets = await _service.GetAllPublicPresetsAsync(cancellationToken);

            return Ok(presets);
        }

        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyCollection<PresetResponse>>> GetMyPresets(CancellationToken cancellationToken = default)
        {
            var presets = await _service.GetAllPresetsByUserAsync(cancellationToken);

            return Ok(presets);
        }

        [HttpGet("admin")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IReadOnlyCollection<PresetResponse>>> GetAllPresetsForAdmin(CancellationToken cancellationToken = default)
        {
            var presets = await _service.GetAllPresetsForAdminAsync(cancellationToken);

            return Ok(presets);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<PresetResponse>> GetPresetById(string id, CancellationToken cancellationToken = default)
        {
            var preset = await _service.GetPresetByIdAsync(id, cancellationToken);

            return Ok(preset);
        }

        [HttpPost]
        public async Task<ActionResult<PresetResponse>> CreatePreset([FromBody] PresetSaveRequest request, CancellationToken cancellationToken)
        {
            var presetResponse = await _service.CreatePresetAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetPresetById),
                new { id = presetResponse.Id },
                presetResponse
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PresetResponse>> UpdatePreset(
            [FromRoute] string id,
            [FromBody] PresetSaveRequest request,
            CancellationToken cancellationToken = default)
        {
            var presetResponse = await _service.UpdatePresetAsync(id, request, cancellationToken);

            return Ok(presetResponse);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePreset(
            [FromRoute] string id,
            CancellationToken cancellationToken = default)
        {
            await _service.DeletePresetAsync(id, cancellationToken);

            return NoContent();
        }

        [HttpPost("{id}/publish")]
        public async Task<ActionResult> PublishPreset([FromRoute] string id, CancellationToken cancellationToken = default)
        {
            await _service.PublishPresetAsync(id, cancellationToken);

            return NoContent();
        }

        [HttpPost("{id}/unpublish")]
        public async Task<ActionResult> UnpublishPreset([FromRoute] string id, CancellationToken cancellationToken = default)
        {
            await _service.UnpublishPresetAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
