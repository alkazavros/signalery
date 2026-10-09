import { z } from 'zod';

export const formFactors = [
  "Unknown",
  "Stompbox",
  "RackUnit",
  "AmplifierHead",
  "ComboAmplifier",
  "SoftwarePlugin",
  "Other",
] as const;

export const deviceTypes = [
  "Compressor",
  "Saturation",
  "Overdrive",
  "Distortion",
  "Fuzz",
  "Boost",
  "Delay",
  "Reverb",
  "Equalizer",
  "Modulation",
  "Filter",
  "Utility",
] as const;

export const numberParameterUnits = [
  "None",
  "Percent",
  "Decibel",
  "Hertz",
  "Kilohertz",
  "Millisecond",
  "Second",
  "Bpm",
  "Cent",
  "Semitone",
  "Ratio",
] as const;

const parameterBase = {
  key: z.string().trim().min(1, "Enter a key"),
  name: z.string().trim().min(1, "Enter a name"),
};

const numberParameterSchema = z.object({
  type: z.literal("number"),
  ...parameterBase,
  minValue: z.number(),
  maxValue: z.number(),
  defaultValue: z.number(),
  step: z.number(),
  unit: z.enum(numberParameterUnits),
});

const booleanParameterSchema = z.object({
  type: z.literal("boolean"),
  ...parameterBase,
  defaultValue: z.boolean(),
  trueLabel: z.string(),
  falseLabel: z.string(),
});

const enumParameterSchema = z.object({
  type: z.literal("enum"),
  ...parameterBase,
  options: z.array(z.string()),
  defaultValue: z.string()
})

export const deviceParameterSchema = z.discriminatedUnion("type", [
  numberParameterSchema,
  booleanParameterSchema,
  enumParameterSchema,
]);

export const deviceBaseSchema = z.object({
  brand: z.string().trim().min(1, "Enter a brand"),
  model: z.string().trim().min(1, "Enter a model"),
  description: z.string().optional(),
  type: z.enum(deviceTypes),
  formFactor: z.enum(formFactors),
  parameters: z.array(deviceParameterSchema),
});

export const deviceSaveSchema = deviceBaseSchema.superRefine(
  (device, context) => {
    const keys = new Set<string>();

    device.parameters.forEach((parameter, index) => {
      const issue = (field: string, message: string) => {
        context.addIssue({
          code: "custom",
          path: ["parameters", index, field],
          message,
        });
      };

      if (keys.has(parameter.key)) {
        issue("key", "Parameter keys must be unique");
      }

      keys.add(parameter.key);

      if (parameter.type === "number") {
        if (parameter.minValue >= parameter.maxValue) {
          issue(
            "maxValue",
            "Maximum must be greater than minimum",
          );
        }

        if (
          parameter.defaultValue < parameter.minValue ||
          parameter.defaultValue > parameter.maxValue
        ) {
          issue(
            "defaultValue",
            "Default must be within the range",
          );
        }
      }

      if (parameter.type === "enum") {
        if (new Set(parameter.options).size !== parameter.options.length) {
          issue("options", "Options must be unique");
        }

        if (!parameter.options.includes(parameter.defaultValue)) {
          issue(
            "defaultValue",
            "Default must match an option",
          );
        }
      }
    });
  },
);

export const deviceResponseSchema = deviceBaseSchema.extend({
  id: z.string(),
});

export type FormFactor = typeof formFactors[number];
export type DeviceType = typeof deviceTypes[number];
export type NumberParameterUnit = typeof numberParameterUnits[number];
export type DeviceParameter = z.infer<typeof deviceParameterSchema>;

export type DeviceResponse = z.infer<typeof deviceResponseSchema>;
export type DeviceSaveRequest = z.infer<typeof deviceSaveSchema>;
