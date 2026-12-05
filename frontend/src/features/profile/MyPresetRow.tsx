import type {PresetResponse} from "@/schemas/preset.ts";
import { Globe, Lock, Pencil, Trash2 } from "lucide-react";
import { Link } from "react-router";

type MyPresetRowProps = {
  preset: PresetResponse,
  isPending: boolean,
  onTogglePublish: (preset: PresetResponse) => void,
  onDelete: (preset: PresetResponse) => void,
}

export function MyPresetRow({
  preset,
  isPending,
  onTogglePublish,
  onDelete,
}: MyPresetRowProps){
  return (
    <div className="my-preset-row">
      <div className="my-preset-main">
        <Link to={`/presets/${preset.id}/edit`}>
          <h3>{preset.name}</h3>
        </Link>
        <p>{preset.description}</p>
        <div className="tags">
          {preset.tags.map((t) => (
            <span key={t}>{t}</span>
          ))}
        </div>
      </div>
      <span
        className={`publication-status ${preset.isPublished ? "published" : ""}`}
      >
        {preset.isPublished ? <Globe size={13} /> : <Lock size={13} />}{" "}
        {preset.isPublished ? "Published" : "Unpublished"}
      </span>
      <div className="my-preset-meta">
        {preset.devices.length} devices
        <span>
          {new Date(preset.lastUpdatedAt).toLocaleDateString("en-US", {
            month: "short",
            day: "numeric",
          })}
        </span>
      </div>
      <div className="row-actions">
        <Link
          className="icon-button"
          aria-label={`Edit ${preset.name}`}
          to={`/presets/${preset.id}/edit`}
        >
          <Pencil size={16} />
        </Link>
        <button
          disabled={isPending}
          className="icon-button"
          aria-label={`${preset.isPublished ? "Unpublish" : "Publish"} ${preset.name}`}
          onClick={() => onTogglePublish(preset)}
        >
          {preset.isPublished ? <Lock size={16} /> : <Globe size={16} />}
        </button>
        <button
          className="icon-button"
          aria-label={`Delete ${preset.name}`}
          onClick={() => onDelete(preset)}
        >
          <Trash2 size={16} />
        </button>
      </div>
    </div>
  )
}
