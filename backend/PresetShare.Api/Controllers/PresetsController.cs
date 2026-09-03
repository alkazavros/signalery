using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;

namespace PresetShare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PresetsController : ControllerBase
    {
        private readonly IPresetService _service;

        public PresetsController(IPresetService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<PresetResponse>>> GetAllPresets(CancellationToken cancellationToken)
        {
            var presets = await _service.GetAllPresetsAsync(cancellationToken);

            return Ok(presets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PresetResponse>> GetPresetById(string id, CancellationToken cancellationToken)
        {
            var preset = await _service.GetPresetByIdAsync(id, cancellationToken);

            if (preset is null) return NotFound();

            return Ok(preset);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<PresetResponse>> CreatePreset([FromBody] PresetSaveRequest preset, CancellationToken cancellationToken)
        {
            var presetResponse = await _service.CreatePresetAsync(preset, cancellationToken);

            return CreatedAtAction(
                nameof(GetPresetById),
                new { id = presetResponse.Id },
                presetResponse
            );
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<PresetResponse>> UpdatePreset(
            [FromRoute] string id,
            [FromBody] PresetSaveRequest preset,
            CancellationToken cancellationToken = default)
        {
            var presetResponse = await _service.UpdatePresetAsync(id, preset, cancellationToken);

            if (presetResponse is null) return NotFound();

            return Ok(presetResponse);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> DeletePreset(
            [FromRoute] string id,
            CancellationToken cancellationToken = default)
        {
            var isDeleted = await _service.DeletePresetAsync(id, cancellationToken);

            if (!isDeleted) return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/publish")]
        [Authorize]
        public async Task<ActionResult> PublishPreset([FromRoute] string id, CancellationToken cancellationToken = default)
        {
            var isPublished = await _service.PublishPresetAsync(id, cancellationToken);

            if (!isPublished) return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/unpublish")]
        [Authorize]
        public async Task<ActionResult> UnpublishPreset([FromRoute] string id, CancellationToken cancellationToken = default)
        {
            var isUnpublished = await _service.UnpublishPresetAsync(id, cancellationToken);

            if (!isUnpublished) return NotFound();

            return NoContent();
        }
    }
}
