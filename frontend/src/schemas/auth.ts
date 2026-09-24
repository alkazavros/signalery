import { z } from "zod";

export const loginRequestSchema = z.object({
  email: z.email(),
  password: z.string().min(1, "Enter your password"),
});

export const registerRequestSchema = loginRequestSchema.extend({
  userName: z.string().trim().min(1, "Enter a username"),
});

export const authResponseSchema = z.object({
  accessToken: z.string(),
  userId: z.string(),
  email: z.string(),
  userName: z.string(),
  userRole: z.string(),
});

export type LoginRequest = z.infer<typeof loginRequestSchema>;
export type RegisterRequest = z.infer<typeof registerRequestSchema>;
export type AuthResponse = z.infer<typeof authResponseSchema>;
