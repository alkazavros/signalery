import type {PresetResponse} from "@/schemas/preset.ts";
import { useQueries } from "@tanstack/react-query";
import {getDeviceById} from "@/api/devicesApi.ts";
import {Link} from "react-router";
import {SignalGraphic} from "@/features/presets/components/SignalGraphic.tsx";
import { ArrowUpRight, Cable } from "lucide-react";

export function PresetCard({
    preset,
    list = false,
  }: {
  preset: PresetResponse;
  list?: boolean;
}) {
  const queries = useQueries({
    queries: [...preset.devices]
      .sort((a, b) => a.position - b.position)
      .map((device) => ({
        queryKey: ["device", device.deviceId],
        queryFn: () => getDeviceById(device.deviceId),
        staleTime: 300000,
      })),
  });

  const devices = queries.flatMap((q) => (q.data ? [q.data] : []));

  return (
    <Link
      to={`/presets/${preset.id}/edit`}
      className={`preset-card ${list ? "list-card" : ""}`}
    >
      <div className="card-art">
        <span className="chain-label">
          SIGNAL CHAIN{" "}
          <span>{String(preset.devices.length).padStart(2, "0")}</span>
        </span>
        <SignalGraphic devices={devices} />
      </div>
      <div className="card-content">
        <div className="card-title">
          <h3>{preset.name}</h3>
          <ArrowUpRight size={19} />
        </div>
        <p>{preset.description}</p>
        <div className="tags">
          {preset.tags.slice(0, 3).map((t) => (
            <span key={t}>{t}</span>
          ))}
        </div>
        <div className="card-meta">
          <span>
            <Cable size={14} />
            {preset.devices.length} devices
          </span>
          <span>
            {new Date(preset.lastUpdatedAt).toLocaleDateString("en-US", {
              month: "short",
              day: "numeric",
            })}
          </span>
        </div>
      </div>
    </Link>
  );
}
