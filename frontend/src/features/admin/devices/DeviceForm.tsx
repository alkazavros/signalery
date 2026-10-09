import {deviceSaveSchema, deviceTypes, formFactors, type DeviceParameter, type DeviceResponse, type DeviceSaveRequest} from "@/schemas/device";
import {useMutation, useQueryClient } from "@tanstack/react-query";
import {useFieldArray, useForm } from "react-hook-form";
import {Link, useNavigate } from "react-router";
import {zodResolver} from "@hookform/resolvers/zod";
import {useEffect, useState} from "react";
import {createDevice, updateDevice} from "@/api/devicesApi.ts";
import {ParameterField, ParameterFields} from "./ParameterFields";
import {ArrowLeft, ChevronDown, ChevronUp, Plus, Save, Trash2 } from "lucide-react";
import { errorMessage } from "@/api/error";

function createDefaultParameter(
  type: DeviceParameter["type"],
  key = "",
  name = "",
): DeviceParameter {
  const base = { key, name };
  if (type === "boolean")
    return {
      type,
      ...base,
      defaultValue: true,
      trueLabel: "On",
      falseLabel: "Off",
    };
  if (type === "enum")
    return { type, ...base, options: ["Option 1"], defaultValue: "Option 1" };
  return {
    type,
    ...base,
    minValue: 0,
    maxValue: 100,
    step: 1,
    defaultValue: 50,
    unit: "Percent",
  };
}

export function DeviceForm({ device }: { device?: DeviceResponse }) {
  const navigate = useNavigate();
  const client = useQueryClient();
  const form = useForm<DeviceSaveRequest>({
    resolver: zodResolver(deviceSaveSchema),
    defaultValues: device
      ? {
        brand: device.brand,
        model: device.model,
        description: device.description,
        type: device.type,
        formFactor: device.formFactor,
        parameters: device.parameters,
      }
      : {
        brand: "",
        model: "",
        description: "",
        type: "Utility",
        formFactor: "Stompbox",
        parameters: [],
      },
  });

  const parameters = useFieldArray({
    control: form.control,
    name: "parameters",
  });

  const values = form.watch("parameters");
  const dirty = form.formState.isDirty;

  useEffect(() => {
    if (!dirty) return;
    const handler = (e: BeforeUnloadEvent) => e.preventDefault();
    window.addEventListener("beforeunload", handler);
    return () => window.removeEventListener("beforeunload", handler);
  }, [dirty]);

  const saveMutation = useMutation({
    mutationFn: (data: DeviceSaveRequest) => device?.id ? updateDevice(device.id, data) : createDevice(data),
    onSuccess: async (result) => {
      form.reset(result);

      client.setQueryData(["device", result.id], result);
      await client.invalidateQueries({ queryKey: ["devices"] });

      navigate("/admin/devices", {
        state: { deviceNotice: device ? "Device updated." : "Device created." },
      });
    },
  });

  const [collapsedParameters, setCollapsedParameters] =
    useState<Set<string>>(new Set());

  function toggleParameter(id: string) {
    setCollapsedParameters((current) => {
      const next = new Set(current);

      if (next.has(id)) {
        next.delete(id);
      } else {
        next.add(id);
      }

      return next;
    });
  }

  return (
    <main className="page editor-page">
      <Link className="back-link" to="/admin/devices">
        <ArrowLeft size={15} /> Manage devices
      </Link>
      <form onSubmit={
        form.handleSubmit((data) => {
          saveMutation.mutate(data);
        })
      }>
        <div className="editor-heading">
          <div>
            <div className="eyebrow">DEVICE EDITOR</div>
            <h1>
              {device ? `${device.brand} ${device.model}` : "New device."}
            </h1>
            <p>
              Define the device and the controls available in a signal chain.
            </p>
          </div>
          <button className="primary" disabled={saveMutation.isPending}>
            <Save size={17} /> {saveMutation.isPending ? "Saving…" : "Save device"}
          </button>
        </div>
        {device && (
          <div className="notice">
            The API prevents changes to devices that are already used in
            presets.
          </div>
        )}
        {saveMutation.isError && (
          <p className="error" role="alert">
            {errorMessage(saveMutation.error)}
          </p>
        )}
        <fieldset className="device-form-fieldset" disabled={saveMutation.isPending}>
          <section className="preset-details">
            <div className="panel-heading">
              <h2>Device details</h2>
            </div>
            <div className="form-stack admin-form-grid">
              <ParameterField form={form} name="brand" label="Brand">
                <input autoFocus {...form.register("brand")} />
              </ParameterField>
              <ParameterField form={form} name="model" label="Model">
                <input {...form.register("model")} />
              </ParameterField>
              <ParameterField form={form} name="type" label="Device type">
                <select {...form.register("type")}>
                  {deviceTypes.map((t) => (
                    <option key={t}>{t}</option>
                  ))}
                </select>
              </ParameterField>
              <ParameterField form={form} name="formFactor" label="Form factor">
                <select {...form.register("formFactor")}>
                  {formFactors.map((f) => (
                    <option value={f} key={f}>
                      {f.replace(/([a-z])([A-Z])/g, "$1 $2")}
                    </option>
                  ))}
                </select>
              </ParameterField>
              <ParameterField form={form} name="description" label="Description">
                <textarea rows={3} {...form.register("description")} />
              </ParameterField>
            </div>
          </section>
          <section className="parameter-panel admin-parameters">
            <div className="panel-heading">
              <div>
                <h2>Parameter definitions</h2>
                <span>{parameters.fields.length} parameters</span>
              </div>
              <button
                type="button"
                className="secondary"
                onClick={() => parameters.append(createDefaultParameter("number"))}
              >
                <Plus size={16} /> Add parameter
              </button>
            </div>
            {!parameters.fields.length && (
              <div className="admin-description muted">
                No parameters yet. Add the controls users should be able to
                adjust.
              </div>
            )}
            <div className="admin-parameter-list">
              {parameters.fields.map((field, index) => {
                const collapsed = collapsedParameters.has(field.id);

                return (
                  <section className="admin-parameter" key={field.id}>
                    <div className="panel-heading">
                      <h3>
                        Parameter {index + 1}
                        {values[index]?.name ? ` · ${values[index].name}` : ""}
                      </h3>
                      <div className="row-actions">
                        <button
                          type="button"
                          className="icon-button"
                          aria-label={
                            collapsed
                              ? `Expand parameter ${index + 1}`
                              : `Collapse parameter ${index + 1}`
                          }
                          aria-expanded={!collapsed}
                          onClick={() => toggleParameter(field.id)}
                        >
                          {collapsed
                            ? <ChevronDown size={16} />
                            : <ChevronUp size={16} />}
                        </button>
                        <button
                          className="icon-button"
                          type="button"
                          aria-label={`Remove parameter ${index + 1}`}
                          onClick={() => parameters.remove(index)}
                        >
                          <Trash2 size={16} />
                        </button>
                      </div>
                    </div>
                    {!collapsed && (
                      <div className="form-stack admin-form-grid">
                        <ParameterField
                          form={form}
                          name={`parameters.${index}.key`}
                          label="Key"
                        >
                          <input
                            {...form.register(`parameters.${index}.key`)}
                            placeholder="e.g. drive"
                          />
                        </ParameterField>
                        <ParameterField
                          form={form}
                          name={`parameters.${index}.name`}
                          label="Name"
                        >
                          <input
                            {...form.register(`parameters.${index}.name`)}
                            placeholder="e.g. Drive"
                          />
                        </ParameterField>
                        <label>
                          Control type
                          <select
                            value={values[index]?.type}
                            onChange={(e) =>
                              parameters.update(
                                index,
                                createDefaultParameter(
                                  e.target.value as DeviceParameter["type"],
                                  values[index].key,
                                  values[index].name,
                                ),
                              )
                            }
                          >
                            <option value="number">Number</option>
                            <option value="boolean">Boolean</option>
                            <option value="enum">Enum</option>
                          </select>
                        </label>
                        <ParameterFields
                          form={form}
                          index={index}
                          parameter={values[index]}
                        />
                      </div>
                    )}
                  </section>
                )
              })}
            </div>
          </section>
        </fieldset>
        <div className="modal-footer">
          <Link className="secondary" to="/admin/devices">
            Back to devices
          </Link>
          <button className="primary" disabled={saveMutation.isPending}>
            {saveMutation.isPending ? "Saving…" : "Save device"}
          </button>
        </div>
      </form>
      <footer>
        <span>PresetShare / Every device has a place.</span>
        <span>Preset settings only. No audio processing.</span>
      </footer>
    </main>
  );
}
