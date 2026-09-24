import {type AuthResponse, authResponseSchema} from "../schemas/auth.ts";

const authKey = "presetshare-auth";

export function getAuth(): AuthResponse | null {
  const storedAuth = localStorage.getItem(authKey);

  if (!storedAuth) {
    return null;
  }

  try {
    return authResponseSchema.parse(JSON.parse(storedAuth));
  }
  catch {
    localStorage.removeItem(authKey);
    return null;
  }
}

export function setAuth(auth: AuthResponse | null) {
  if (auth) localStorage.setItem(authKey, JSON.stringify(auth));
  else localStorage.removeItem(authKey);
  window.dispatchEvent(new Event("authchange"));
}
