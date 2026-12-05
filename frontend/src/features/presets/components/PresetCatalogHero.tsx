import { ArrowRight } from "lucide-react";
import {SignalGraphic} from "@/features/presets/components/SignalGraphic.tsx";
import type {DeviceResponse} from "@/schemas/device.ts";

const number = (key: string, name: string, defaultValue = 50) => ({
  type: "number" as const,
  key,
  name,
  minValue: 0,
  maxValue: 100,
  step: 1,
  unit: "Percent" as const,
  defaultValue,
});

const enabled = {
  type: "boolean" as const,
  key: "enabled",
  name: "Enabled",
  defaultValue: true,
  trueLabel: "On",
  falseLabel: "Off",
};

const featuredDevices: DeviceResponse[] = [
  {
    id: "d1",
    brand: "MXR",
    model: "M102 Dyna Comp",
    description: "Classic guitar compressor pedal creating sustained, percussive clean lines and country twang.",
    type: "Compressor",
    formFactor: "Stompbox",
    parameters: [
      number("level", "Level"),
      number("tone", "Tone"),
      number("attack", "Attack", 35),
      number("sustain", "Sustain", 60),
      enabled,
    ],
  },
  {
    id: "d3",
    brand: "Strymon",
    model: "TimeLine",
    description: "Flagship studio-grade stereo delay workstation featuring 12 individual delay machines.",
    type: "Delay",
    formFactor: "Stompbox",
    parameters: [
      { ...number("time", "Time", 420), maxValue: 1000, unit: "Millisecond" },
      number("mix", "Mix", 32),
      number("repeats", "Repeats", 45),
      enabled,
    ],
  },
  {
    id: "d4",
    brand: "Strymon",
    model: "BigSky",
    description: "Premium multi-algorithm studio reverberator engineered for expansive ambient textures and lush spaces.",
    type: "Reverb",
    formFactor: "Stompbox",
    parameters: [
      number("effect_level", "Effect level", 62),
      number("tone", "Tone", 48),
      number("time", "Time", 74),
      {
        type: "enum",
        key: "mode",
        name: "Mode",
        options: ["room", "hall", "plate", "spring", "shimmer"],
        defaultValue: "plate",
      },
      enabled,
    ],
  }
];

function FeaturedChain() {

  return (
    <SignalGraphic devices={featuredDevices} large />
  )
}

type PresetCatalogHeroProps = {
  updateSearchParameters: (key: string, value: string) => void;
};

export function PresetCatalogHero({updateSearchParameters}: PresetCatalogHeroProps) {

  return(
    <div className="feature-strip">
      <div className="feature-copy">
        <span className="eyebrow">FROM THE COMMUNITY</span>
        <h2>
          Small chain.
          <br />
          {" "}
          <span>Endless possibilities.</span>
        </h2>
        <p>
          A few carefully chosen devices.
          <br />{" "}A whole new direction for your sound.
        </p>
        <button
          className="text-link"
          onClick={() => updateSearchParameters("tag", "ambient")}
        >
          Explore ambient presets <ArrowRight size={17} />
        </button>
      </div>
      <div className="feature-diagram">
        <div className="feature-caption">
          <span>THE AMBIENT ESSENTIALS</span>
          <span>INPUT → OUTPUT</span>
        </div>
        <FeaturedChain />
        <div className="feature-foot">
          <span>COMPRESS → ECHO → SPACE</span>
          <span>Three devices. One starting point.</span>
        </div>
      </div>
    </div>
  )
}
