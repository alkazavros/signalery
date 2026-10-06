import type {DeviceResponse} from "@/schemas/device.ts";
import {ArrowRight, Plus} from "lucide-react";
import {DeviceBlock} from "@/features/devices/components/DeviceBlock.tsx";

type SignalChainDevice = {
  deviceId: string;
  queryDevice?: DeviceResponse;
  isError: boolean;
};

type SignalChainPanelProps = {
  devices: SignalChainDevice[];
  selected: number;
  readOnly: boolean;
  onSelect: (selected: number) => void;
  onAddDevice: () => void;
};

export function SignalChainPanel({
  devices,
  selected,
  readOnly,
  onSelect,
  onAddDevice} : SignalChainPanelProps) {
  return (
    <section className="chain-panel">
      <div className="panel-heading">
        <div>
          <h2>Signal chain</h2>
          <span>{devices.length} devices</span>
        </div>
        {!readOnly && (
          <button
            type="button"
            className="secondary"
            onClick={onAddDevice}
          >
            <Plus size={16} /> Add device
          </button>
        )}
      </div>
      <div className="editor-chain">
        <span className="port-label">INPUT</span>
        <div className="chain-track">
          {devices.map((device, i) => (
            <div className="editor-device-wrap" key={`${i}-${device.deviceId}`}>
              <button
                type="button"
                aria-label={`Select device ${i + 1}: ${device.queryDevice?.model || "Loading"}`}
                aria-pressed={selected === i}
                className={`editor-device ${selected === i ? "selected" : ""}`}
                onClick={() => onSelect(i)}
              >
                <span className="device-position">
                  {String(i + 1).padStart(2, "0")}
                </span>
                {device.queryDevice ? (
                  <DeviceBlock device={device.queryDevice} />
                ) : (
                  <div className="unavailable-device">
                    {device.isError ? "Device unavailable" : "Loading…"}
                  </div>
                )}
                <span className="device-type-label">
                  {device.queryDevice?.type || "Device"}
                </span>
              </button>
              <ArrowRight className="chain-arrow" size={18} />
            </div>
          ))}
          {!readOnly && (
            <button
              type="button"
              className="chain-add"
              onClick={onAddDevice}
            >
              <Plus size={24} />
              <span>Add device</span>
            </button>
          )}
          {readOnly && !devices.length && (
            <p className="muted">This preset has no devices.</p>
          )}
        </div>
        <span className="port-label">OUTPUT</span>
      </div>
      <div className="chain-bottom">
        <span>Signal flows from left to right</span>
        <span>
              {readOnly
                ? "Select a device to inspect its settings"
                : "Select a device to shape its settings"}
            </span>
      </div>
    </section>
  );
}
