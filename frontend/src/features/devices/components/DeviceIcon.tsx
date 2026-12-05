import {Activity, AudioLines, Radio, SlidersHorizontal, Waves, Zap} from "lucide-react";
import type {DeviceResponse} from "@/schemas/device.ts";

export function DeviceIcon({
    type,
    size = 22,
  }: {
  type: DeviceResponse["type"];
  size?: number;
}) {
  const Icon =
    type === "Reverb"
      ? Waves
      : type === "Delay"
        ? Radio
        : type === "Overdrive" || type === "Distortion" || type === "Fuzz"
          ? Zap
          : type === "Equalizer"
            ? SlidersHorizontal
            : type === "Compressor"
              ? Activity
              : AudioLines;
  return <Icon size={size} strokeWidth={1.6} />;
}
