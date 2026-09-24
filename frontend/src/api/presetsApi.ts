import {type PagedResponse, pagedResponseSchema} from "../schemas/common.ts";
import {type PresetResponse, type PresetSaveRequest, presetSaveSchema, presetResponseSchema} from "../schemas/preset.ts";
import {client} from "./client.ts";

export type BasePresetFilters = {
  search?: string;
  tag?: string;
  deviceId?: string;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
};

export type PublicPresetFilters = BasePresetFilters & {
  userId?: string;
};

export type MyPresetFilters = BasePresetFilters & {
  isPublished?: boolean;
};

export type AdminPresetFilters = BasePresetFilters & {
  userId?: string;
  isPublished?: boolean;
};

export async function getPublicPresets(filters: PublicPresetFilters = {}): Promise<PagedResponse<PresetResponse>> {
  return pagedResponseSchema(presetResponseSchema).parse((await client.get("/api/presets", { params: filters })).data);
}

export async function getMyPresets(filters: MyPresetFilters = {}): Promise<PagedResponse<PresetResponse>> {
  return pagedResponseSchema(presetResponseSchema).parse((await client.get("/api/presets/my", { params: filters })).data);
}

export async function getAdminPresets(filters: AdminPresetFilters = {}): Promise<PagedResponse<PresetResponse>> {
  return pagedResponseSchema(presetResponseSchema).parse((await client.get("/api/presets/admin", { params: filters })).data);
}

export async function getPresetById(id: string): Promise<PresetResponse> {
  return presetResponseSchema.parse((await client.get(`/api/presets/${id}`)).data);
}

export async function createPreset(body: PresetSaveRequest): Promise<PresetResponse> {
  const request = presetSaveSchema.parse(body);
  return presetResponseSchema.parse((await client.post("/api/presets", request)).data);
}

export async function updatePreset(id: string, body: PresetSaveRequest): Promise<PresetResponse> {
  const request = presetSaveSchema.parse(body);
  return presetResponseSchema.parse((await client.put(`/api/presets/${id}`, request)).data);
}

export async function deletePreset(id: string) {
  await client.delete(`/api/presets/${id}`);
}

export async function publishPreset(id: string) {
  await client.post(`/api/presets/${id}/publish`);
}

export async function unpublishPreset(id: string) {
  await client.post(`/api/presets/${id}/unpublish`);
}
