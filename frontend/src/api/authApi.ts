import {
  type AuthResponse,
  authResponseSchema,
  type LoginRequest,
  loginRequestSchema,
  type RegisterRequest,
  registerRequestSchema
} from "../schemas/auth.ts";
import {client} from "./client.ts";

export async function login(body: LoginRequest): Promise<AuthResponse>{
  const request = loginRequestSchema.parse(body);
  return authResponseSchema.parse(
    (await client.post("/api/auth/login", request)).data,
  );
}

export async function register(body: RegisterRequest): Promise<AuthResponse>{
  const request = registerRequestSchema.parse(body);
  return authResponseSchema.parse(
    (await client.post("/api/auth/register", request)).data,
  );
}
