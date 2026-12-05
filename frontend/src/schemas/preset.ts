import { z } from "zod";

export const parameterValueSchema = z.discriminatedUnion("type", [
  z.object({ type: z.literal("number"), key: z.string(), value: z.number() }),
  z.object({ type: z.literal("boolean"), key: z.string(), value: z.boolean() }),
  z.object({ type: z.literal("enum"), key: z.string(), value: z.string() }),
]);

export const presetDeviceSaveSchema = z.object({
  deviceId: z.string(),
  position: z.number().int().nonnegative(),
  values: z.array(parameterValueSchema),
});

export const presetDeviceSchema = presetDeviceSaveSchema.extend({
  id: z.string(),
});

export const presetSaveSchema = z.object({
  name: z.string().trim().min(1, "Give your preset a name"),
  description: z.string().optional(),
  isPublished: z.boolean(),
  devices: z.array(presetDeviceSaveSchema),
  tags: z.array(z.string()),
});

export const presetResponseSchema = presetSaveSchema.extend({
  id: z.string(),
  userId: z.string(),
  devices: z.array(presetDeviceSchema),
  createdAt: z.string(),
  lastUpdatedAt: z.string(),
});

export type ParameterValue = z.infer<typeof parameterValueSchema>;
export type PresetDeviceSave = z.infer<typeof presetDeviceSaveSchema>;

export type PresetResponse = z.infer<typeof presetResponseSchema>;
export type PresetSaveRequest = z.infer<typeof presetSaveSchema>;
