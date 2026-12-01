import { z } from "zod";

export const loginRequestSchema = z.object({
  email: z.email(),
  password: z.string().min(1, "Enter your password"),
});

export const registerRequestSchema = z.object({
  email: z.email(),
  userName: z.string().trim().min(1, "Enter a username"),
  password: z.string()
    .min(8, "Password must contain at least 8 characters")
    .max(100, "Password must not exceed 100 characters")
    .regex(/[A-Z]/, "Password must contain at least one uppercase letter")
    .regex(/[a-z]/, "Password must contain at least one lowercase letter")
    .regex(/[0-9]/, "Password must contain at least one number")
    .regex(
      /[^\p{L}\p{Mn}\p{Nd}\p{Pc}]|_/u,
      "Password must contain at least one special symbol"
    ),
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
