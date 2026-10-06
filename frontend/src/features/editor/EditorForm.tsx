import {
  type PresetDeviceSave,
  type PresetResponse,
  type PresetSaveRequest,
  presetSaveSchema
} from "@/schemas/preset.ts";
import {useAuth} from "@/features/auth/useAuth.ts";
import {Link, useNavigate} from "react-router";
import {useMutation, useQueries, useQueryClient} from "@tanstack/react-query";
import {useEffect, useState} from "react";
import {useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {getDeviceById} from "@/api/devicesApi.ts";
import {createPreset, updatePreset} from "@/api/presetsApi.ts";
import type {DeviceResponse} from "@/schemas/device.ts";
import {
  ArrowLeft,
  ArrowRight,
  Check,
  ChevronLeft,
  ChevronRight,
  Lock,
  Plus,
  Save,
  SlidersHorizontal, Trash2, X
} from "lucide-react";
import {errorMessage} from "@/api/error.ts";
import {DeviceBlock} from "@/features/devices/components/DeviceBlock.tsx";
import {ParameterControl} from "@/features/editor/ParameterControl.tsx";
import {Empty} from "@/shared/ui/Empty.tsx";
import DeviceCatalogDialog from "@/features/editor/DeviceCatalogDialog.tsx";
import {AuthDialog} from "@/features/auth/AuthDialog.tsx";
import {SignalChainPanel} from "@/features/editor/SignalChainPanel.tsx";

export function EditorForm({ preset }: { preset?: PresetResponse }) {
  const auth = useAuth();
  const navigate = useNavigate();
  const client = useQueryClient();
  const readOnly = !!preset && preset.userId !== auth?.userId;

  const [catalog, setCatalog] = useState(false);
  const [authOpen, setAuthOpen] = useState(false);
  const [selected, setSelected] = useState<number>(0);
  const [tagInput, setTagInput] = useState("");
  const [saved, setSaved] = useState(false);

  const form = useForm<PresetSaveRequest>({
    resolver: zodResolver(presetSaveSchema),
    defaultValues: preset
      ? {
        name: preset.name,
        description: preset.description,
        isPublished: preset.isPublished,
        devices: [...preset.devices]
          .sort((a, b) => a.position - b.position)
          .map(({ deviceId, values }, position) => ({
            deviceId,
            values,
            position,
          })),
        tags: preset.tags,
      }
      : {
        name: "",
        description: "",
        isPublished: false,
        devices: [],
        tags: [],
      },
  });

  const data = form.watch();
  const queries = useQueries({
    queries: data.devices.map((d) => ({
      queryKey: ["device", d.deviceId],
      queryFn: () => getDeviceById(d.deviceId),
      staleTime: 300000,
    })),
  });

  const selectedDevice = queries[selected]?.data;
  const dirty = form.formState.isDirty;

  useEffect(() => {
    if (!dirty) return;
    const before = (event: BeforeUnloadEvent) => event.preventDefault();
    window.addEventListener("beforeunload", before);
    return () => window.removeEventListener("beforeunload", before);
  }, [dirty]);

  const saveMutation = useMutation({
    mutationFn: (body: PresetSaveRequest) => preset?.id ? updatePreset(preset?.id, body) : createPreset(body),

    onSuccess: (result) => {
      form.reset(result);
      setSaved(true);
      client.invalidateQueries({ queryKey: ["presets"] });
      client.invalidateQueries({ queryKey: ["my-presets"] });
      client.setQueryData(["preset", result.id, auth?.userId], result);
      if (!preset) navigate(`/presets/${result.id}/edit`, { replace: true });
    },
  });

  function updateChain(devices: PresetSaveRequest["devices"]) {
    form.setValue(
      "devices",
      devices.map((d, position) => ({ ...d, position })),
      { shouldDirty: true },
    );
    setSaved(false);
  }

  function createPresetDevice(
    device: DeviceResponse,
    position: number
  ): PresetDeviceSave {
    return {
      deviceId: device.id,
      position: position,
      values: device.parameters.map((p) => {
        switch (p.type) {
          case "number":
            return {
              type: "number",
              key: p.key,
              value: p.defaultValue,
            };

          case "boolean":
            return {
              type: "boolean",
              key: p.key,
              value: p.defaultValue,
            };

          case "enum":
            return {
              type: "enum",
              key: p.key,
              value: p.defaultValue,
            };
        }
      }),
    }
  }

  function add(d: DeviceResponse) {
    const devices = form.getValues("devices");
    const newIndex = devices.length;

    updateChain([
      ...devices,
      createPresetDevice(d, newIndex),
    ]);

    setSelected(newIndex);
  }

  function move(direction: -1 | 1) {
    const list = [...data.devices];
    const next = selected + direction;

    if (next < 0 || next >= list.length) return;
    [list[selected], list[next]] = [list[next], list[selected]];

    updateChain(list);
    setSelected(next);
  }

  function remove() {
    updateChain(data.devices.filter((_, i) => i !== selected));
    setSelected(Math.max(0, selected - 1));
  }

  function addTag() {
    const tag = tagInput.trim().toLowerCase();
    if (tag && !data.tags.includes(tag))
      form.setValue("tags", [...data.tags, tag], { shouldDirty: true });
    setTagInput("");
  }

  const chainDevices = data.devices.map((presetDevice, index) => ({
    deviceId: presetDevice.deviceId,
    queryDevice: queries[index].data,
    isError: queries[index].isError
  }))

  return (
    <main className="page editor-page">
      <Link
        to={preset && auth?.userId === preset.userId ? "/profile" : "/"}
        className="back-link"
      >
        <ArrowLeft size={15} />{" "}
        {preset && auth?.userId === preset.userId
          ? "My presets"
          : "Explore presets"}
      </Link>
      <form
        onSubmit={form.handleSubmit((body) => {
          if (!auth) {
            setAuthOpen(true);
            return;
          }
          saveMutation.mutate(body);
        })}
      >
        <div className="editor-heading">
          <div>
            <div className="eyebrow">
              {readOnly ? "COMMUNITY PRESET" : "YOUR SIGNAL WORKSPACE"}
            </div>
            <h1>{preset?.name || "A new direction."}</h1>
            <p>
              {readOnly
                ? "A closer look at the devices and settings behind this preset."
                : "A great chain starts with one device. Build your sound, one step at a time."}
            </p>
          </div>
          {readOnly ? (
            <span className="view-badge">
              <Lock size={13} /> View only
            </span>
          ) : (
            <button className="primary" disabled={saveMutation.isPending}>
              {saveMutation.isPending ? (
                "Saving…"
              ) : saved && !dirty ? (
                <>
                  <Check size={17} />
                  Saved
                </>
              ) : (
                <>
                  <Save size={17} />
                  Save preset
                </>
              )}
            </button>
          )}
        </div>
        {saveMutation.isError && (
          <p className="error" role="alert">
            {errorMessage(saveMutation.error)}
          </p>
        )}
        <SignalChainPanel
          devices={chainDevices}
          selected={selected}
          readOnly={readOnly}
          onSelect={setSelected}
          onAddDevice={() => setCatalog(true)}
        />
        <div className="editor-bottom">
          <section className="parameter-panel">
            <div className="panel-heading">
              <div>
                <SlidersHorizontal size={17} />
                <h2>Device settings</h2>
              </div>
              {selectedDevice && !readOnly && (
                <div className="device-actions">
                  <button
                    type="button"
                    className="icon-button"
                    disabled={selected === 0}
                    aria-label="Move device left"
                    onClick={() => move(-1)}
                  >
                    <ChevronLeft size={17} />
                  </button>
                  <button
                    type="button"
                    className="icon-button"
                    disabled={selected === data.devices.length - 1}
                    aria-label="Move device right"
                    onClick={() => move(1)}
                  >
                    <ChevronRight size={17} />
                  </button>
                  <button
                    type="button"
                    className="icon-button"
                    aria-label="Remove device"
                    onClick={remove}
                  >
                    <Trash2 size={15} />
                  </button>
                </div>
              )}
            </div>
            {selectedDevice ? (
              <>
                <div className="selected-device-summary">
                  <DeviceBlock device={selectedDevice} />
                  <div>
                    <span className="eyebrow">
                      {selectedDevice.type} /{" "}
                      {selectedDevice.formFactor.replace(/([a-z])([A-Z])/g, "$1 $2")}
                    </span>
                    <h2>
                      {selectedDevice.brand} {selectedDevice.model}
                    </h2>
                    <p>{selectedDevice.description}</p>
                  </div>
                </div>
                <div className="parameter-controls">
                  {selectedDevice.parameters.map((p) => {
                    const index = data.devices[selected].values.findIndex(
                      (v) => v.key === p.key,
                    );
                    if (index < 0)
                      return (
                        <p key={p.key} className="muted">
                          {p.name}: no saved value
                        </p>
                      );
                    const value = data.devices[selected].values[index];
                    const field =
                      `devices.${selected}.values.${index}.value` as const;
                    return (
                      <ParameterControl
                        key={`${selected}-${p.key}`}
                        parameter={p}
                        value={value.value}
                        readOnly={readOnly}
                        onChange={(v) => {
                          form.setValue(field, v, { shouldDirty: true });
                          setSaved(false);
                        }}
                      />
                    );
                  })}
                </div>
              </>
            ) : (
              <Empty
                title={
                  data.devices.length
                    ? "Select a device"
                    : "Your chain is a blank canvas"
                }
              >
                <p>
                  {data.devices.length
                    ? "Choose a device above to see its controls."
                    : "Add your first device to start shaping your preset."}
                </p>
                {!readOnly && (
                  <button
                    type="button"
                    className="secondary"
                    onClick={() => setCatalog(true)}
                  >
                    <Plus size={16} /> Browse devices
                  </button>
                )}
              </Empty>
            )}
          </section>
          <aside className="preset-details">
            <div className="panel-heading">
              <h2>Preset details</h2>
              {!readOnly && (
                <span className="small-status">
                  {data.isPublished ? "Published" : "Unpublished"}
                </span>
              )}
            </div>
            <div className="form-stack">
              <label>
                Preset name
                <input
                  placeholder="Give your signal a name"
                  readOnly={readOnly}
                  {...form.register("name")}
                />
                <span className="field-error">
                  {form.formState.errors.name?.message}
                </span>
              </label>
              <label>
                Description
                <textarea
                  rows={4}
                  placeholder="What makes this chain yours?"
                  readOnly={readOnly}
                  {...form.register("description")}
                />
              </label>
              <div className="field-label">
                Tags
                <div className="tag-input">
                  <div className="tags">
                    {data.tags.map((t) => (
                      <span key={t}>
                        {t}
                        {!readOnly && (
                          <button
                            type="button"
                            aria-label={`Remove tag ${t}`}
                            onClick={() =>
                              form.setValue(
                                "tags",
                                data.tags.filter((tag) => tag !== t),
                                { shouldDirty: true },
                              )
                            }
                          >
                            <X size={12} />
                          </button>
                        )}
                      </span>
                    ))}
                  </div>
                  {!readOnly && (
                    <div>
                      <input
                        aria-label="Add a tag"
                        placeholder="Add a tag…"
                        value={tagInput}
                        onChange={(e) => setTagInput(e.target.value)}
                        onKeyDown={(e) => {
                          if (e.key === "Enter" || e.key === ",") {
                            e.preventDefault();
                            addTag();
                          }
                        }}
                        onBlur={addTag}
                      />
                      <button
                        type="button"
                        className="icon-button"
                        aria-label="Add tag"
                        onClick={addTag}
                      >
                        <Plus size={15} />
                      </button>
                    </div>
                  )}
                </div>
              </div>
              {!readOnly && (
                <label className="publish-field">
                  <span>
                    <strong>Publish preset</strong>
                    <small>Make it discoverable in Explore.</small>
                  </span>
                  <input
                    type="checkbox"
                    className="switch"
                    {...form.register("isPublished")}
                  />
                </label>
              )}
              {readOnly && (
                <Link
                  to={`/?userId=${encodeURIComponent(preset!.userId)}`}
                  className="text-link"
                >
                  More from this creator <ArrowRight size={16} />
                </Link>
              )}
            </div>
          </aside>
        </div>
      </form>
      {catalog && <DeviceCatalogDialog onClose={() => setCatalog(false)} onAdd={add} />}{" "}
      {authOpen && <AuthDialog onClose={() => setAuthOpen(false)} />}
      <footer>
        <span>PresetShare / Every device has a place.</span>
        <span>Preset settings only. No audio processing.</span>
      </footer>
    </main>
  );
}
