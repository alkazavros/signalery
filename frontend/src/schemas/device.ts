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
  key: z.string(),
  name: z.string()
};

export const deviceParameterSchema = z.discriminatedUnion("type", [
  z.object({
    ...parameterBase,
    type: z.literal("number"),
    minValue: z.number(),
    maxValue: z.number(),
    defaultValue: z.number(),
    step: z.number(),
    unit: z.enum(numberParameterUnits),
  }),
  z.object({
    ...parameterBase,
    type: z.literal("boolean"),
    defaultValue: z.boolean(),
    trueLabel: z.string(),
    falseLabel: z.string(),
  }),
  z.object({
    ...parameterBase,
    type: z.literal("enum"),
    options: z.array(z.string()),
    defaultValue: z.string(),
  })
]);

export const deviceSaveSchema = z.object({
  brand: z.string(),
  model: z.string(),
  description: z.string().optional(),
  type: z.enum(deviceTypes),
  formFactor: z.enum(formFactors),
  parameters: z.array(deviceParameterSchema),
});

export const deviceResponseSchema = deviceSaveSchema.extend({
  id: z.string(),
});

export type FormFactor = typeof formFactors[number];
export type DeviceType = typeof deviceTypes[number];
export type NumberParameterUnit = typeof numberParameterUnits[number];
export type DeviceParameter = z.infer<typeof deviceParameterSchema>;

export type DeviceResponse = z.infer<typeof deviceResponseSchema>;
export type DeviceSaveRequest = z.infer<typeof deviceSaveSchema>;
