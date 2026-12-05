import {type DeviceParameter, type DeviceSaveRequest, numberParameterUnits} from "@/schemas/device";
import type { ReactNode } from "react";
import {Controller, type FieldPath, type UseFormReturn} from "react-hook-form";

type ParameterFieldPropsType = {
  form: UseFormReturn<DeviceSaveRequest>;
  name: FieldPath<DeviceSaveRequest>;
  label: string;
  children: ReactNode;
};

export function ParameterField({
    form,
    name,
    label,
    children,
  }: ParameterFieldPropsType) {
  const error = form.getFieldState(name, form.formState).error;
  return (
    <label>
      {label}
      {children}
      {error && (
        <span className="field-error" role="alert">
          {error.message ||
            "Options must contain a non-empty value on every line."}
        </span>
      )}
    </label>
  );
}

type ParameterFieldsPropsType = {
  form: UseFormReturn<DeviceSaveRequest>;
  index: number;
  parameter: DeviceParameter;
};

export function ParameterFields({
    form,
    index,
    parameter,
  }: ParameterFieldsPropsType) {
  const prefix = `parameters.${index}` as const;
  if (parameter.type === "number")
    return (
      <>
        {(
          [
            ["minValue", "Minimum"],
            ["maxValue", "Maximum"],
            ["step", "Step"],
            ["defaultValue", "Default value"],
          ] as const
        ).map(([key, label]) => (
          <ParameterField key={key} form={form} name={`${prefix}.${key}`} label={label}>
            <input
              type="number"
              step="any"
              {...form.register(`${prefix}.${key}`, { valueAsNumber: true })}
            />
          </ParameterField>
        ))}
        <ParameterField form={form} name={`${prefix}.unit`} label="Unit">
          <select {...form.register(`${prefix}.unit`)}>
            {numberParameterUnits.map((unit) => (
              <option key={unit}>{unit}</option>
            ))}
          </select>
        </ParameterField>
      </>
    );

  if (parameter.type === "boolean")
    return (
      <>
        <ParameterField form={form} name={`${prefix}.trueLabel`} label="True label">
          <input {...form.register(`${prefix}.trueLabel`)} />
        </ParameterField>
        <ParameterField form={form} name={`${prefix}.falseLabel`} label="False label">
          <input {...form.register(`${prefix}.falseLabel`)} />
        </ParameterField>
        <label className="publish-field">
          <span>
            Default value: {parameter.defaultValue ? "True" : "False"}
          </span>
          <input
            type="checkbox"
            className="switch"
            {...form.register(`${prefix}.defaultValue`)}
          />
        </label>
      </>
    );

  return (
    <>
      <ParameterField
        form={form}
        name={`${prefix}.options`}
        label="Options (one per line)"
      >
        <Controller
          control={form.control}
          name={`${prefix}.options`}
          render={({ field }) => (
            <textarea
              rows={4}
              name={field.name}
              ref={field.ref}
              onBlur={field.onBlur}
              value={field.value.join("\n")}
              onChange={(e) => field.onChange(e.target.value.split("\n"))}
            />
          )}
        />
      </ParameterField>
      <ParameterField form={form} name={`${prefix}.defaultValue`} label="Default option">
        <select {...form.register(`${prefix}.defaultValue`)}>
          <option value="">Choose an option</option>
          {parameter.options.map((option, i) => (
            <option key={i} value={option.trim()}>
              {option.trim()}
            </option>
          ))}
        </select>
      </ParameterField>
    </>
  );
}
