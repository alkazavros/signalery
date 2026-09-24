import axios from "axios";
import {getAuth, setAuth} from "./authStorage.ts";

const baseURL = import.meta.env.VITE_API_BASE_URL;

if (!baseURL) {
  throw new Error("VITE_API_BASE_URL is not configured.");
}

export const client = axios.create({
  baseURL,
  timeout: 15000,
});

client.interceptors.request.use((config) => {
  const auth = getAuth();
  if (auth) config.headers.Authorization = `Bearer ${auth.accessToken}`;
  return config;
});

client.interceptors.response.use(
  (r) => r,
  (e) => {
    if (e.response?.status === 401) setAuth(null);
    return Promise.reject(e);
  },
);
