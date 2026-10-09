import type {DeviceResponse} from "@/schemas/device.ts";
import {DeviceBlock} from "@/features/devices/components/DeviceBlock.tsx";
import {ArrowRight} from "lucide-react";

export function SignalGraphic({
    devices,
    large = false,
  }: {
  devices: DeviceResponse[];
  large?: boolean;
}) {
  return (
    <div className={`signal-graphic ${large ? "large" : ""}`}>
      <span className="signal-terminal" />
      <span className="signal-wire" />
      {devices.slice(0, 3).map((d, i) => (
        <div className={`signal-item signal-item-${i+1}`} key={`${d.id}-${i}`}>
          <DeviceBlock device={d} mini={!large} />
        </div>
      ))}
      <ArrowRight size={15} className="signal-end" />
    </div>
  );
}
