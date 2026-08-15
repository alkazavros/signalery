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
        public async Task<ActionResult<PresetResponse>> CreatePreset([FromBody]PresetSaveRequest preset, CancellationToken cancellationToken)
        {
            var presetResponse = await _service.CreatePresetAsync(preset, cancellationToken);

            return CreatedAtAction(
                nameof(GetPresetById),
                new { id = presetResponse.Id },
                presetResponse
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePreset([FromRoute]PresetSaveRequest preset, CancellationToken cancellationToken = default)
        {

        }
    }
}
