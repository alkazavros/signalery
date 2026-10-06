import type {DeviceParameter} from "@/schemas/device.ts";

const units: Record<string, string> = {
  None: "",
  Percent: "%",
  Decibel: "dB",
  Hertz: "Hz",
  Kilohertz: "kHz",
  Millisecond: "ms",
  Second: "s",
  Bpm: "BPM",
  Cent: "ct",
  Semitone: "st",
  Ratio: "",
};
export function ParameterControl({
    parameter: p,
    value,
    readOnly,
    onChange,
  }: {
  parameter: DeviceParameter;
  value: number | string | boolean;
  readOnly: boolean;
  onChange: (v: number | string | boolean) => void;
}) {
  if (p.type === "boolean")
    return (
      <label className="parameter-boolean">
        <span>{p.name}</span>
        <span className="toggle-label">
          {value ? p.trueLabel : p.falseLabel}
          <input
            type="checkbox"
            className="switch"
            checked={!!value}
            disabled={readOnly}
            onChange={(e) => onChange(e.target.checked)}
          />
        </span>
      </label>
    );
  if (p.type === "enum")
    return (
      <label className="parameter-enum">
        <span>{p.name}</span>
        <select
          value={String(value)}
          disabled={readOnly}
          onChange={(e) => onChange(e.target.value)}
        >
          {p.options.map((o) => (
            <option key={o}>{o}</option>
          ))}
        </select>
      </label>
    );
  return (
    <label className="parameter-number">
      <div>
        <span>{p.name}</span>
        <output>
          {Number(value)} <small>{units[p.unit]}</small>
        </output>
      </div>
      <input
        aria-label={p.name}
        type="range"
        min={p.minValue}
        max={p.maxValue}
        step={p.step}
        value={Number(value)}
        disabled={readOnly}
        onChange={(e) => onChange(Number(e.target.value))}
      />
      <div className="range-extents">
        <span>
          {p.minValue}
          {units[p.unit]}
        </span>
        <span>
          {p.maxValue}
          {units[p.unit]}
        </span>
      </div>
    </label>
  );
}
