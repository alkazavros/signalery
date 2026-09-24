import {type PagedResponse, pagedResponseSchema} from "../schemas/common.ts";
import {type DeviceResponse, type DeviceSaveRequest, deviceSaveSchema, deviceResponseSchema} from "../schemas/device.ts";
import {client} from "./client.ts";

export type DeviceFilters = {
  search?: string;
  brand?: string;
  model?: string;
  type?: string;
  formFactor?: string;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export async function getDevices(filters: DeviceFilters = {}): Promise<PagedResponse<DeviceResponse>> {
  return pagedResponseSchema(deviceResponseSchema).parse((await client.get("/api/devices", { params: filters })).data);
}

export async function getDeviceById(id: string): Promise<DeviceResponse> {
  return deviceResponseSchema.parse((await client.get(`/api/devices/${id}`)).data);
}

export async function createDevice(body: DeviceSaveRequest): Promise<DeviceResponse> {
  const request = deviceSaveSchema.parse(body);
  return deviceResponseSchema.parse((await client.post("/api/devices", request)).data);
}

export async function updateDevice(id: string, body: DeviceSaveRequest): Promise<DeviceResponse> {
  const request = deviceSaveSchema.parse(body);
  return deviceResponseSchema.parse((await client.put(`/api/devices/${id}`, request)).data);
}

export async function deleteDevice(id: string) {
  await client.delete(`/api/devices/${id}`);
}
