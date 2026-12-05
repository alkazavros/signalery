import type {DeviceResponse} from "@/schemas/device.ts";
import {DeviceIcon} from "../components/DeviceIcon.tsx";

const typeCode: Record<DeviceResponse["type"], string> = {
  Compressor: "CMP",
  Overdrive: "DRV",
  Distortion: "DST",
  Fuzz: "FZZ",
  Delay: "DLY",
  Reverb: "RVB",
  Modulation: "MOD",
  Boost: "BST",
  Equalizer: "EQ",
  Saturation: "SAT",
  Filter: "FLT",
  Utility: "UTL",
};

export function DeviceBlock({
    device,
    mini = false,
  }: {
  device: DeviceResponse;
  mini?: boolean;
}) {
  return (
    <div
      className={`device-block ${mini ? "mini" : ""}`}
      data-type={device.type}
    >
      <div className="device-top">
        <span>{typeCode[device.type]}</span>
        <DeviceIcon type={device.type} size={mini ? 17 : 25} />
      </div>
      <div className="device-bottom">
        <span title={device.brand}>{device.brand}</span>
        <strong title={device.model}>{device.model}</strong>
      </div>
      <div className="device-screw" />
    </div>
  );
}
