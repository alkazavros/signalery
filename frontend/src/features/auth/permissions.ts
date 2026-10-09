import type {AuthResponse} from "@/schemas/auth.ts";

export const isAdmin = (auth: AuthResponse | null) => auth?.userRole.trim().toLowerCase() === "admin";
