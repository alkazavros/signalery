import {useEffect, useState} from "react";
import {getAuth} from "@/api/authStorage.ts";

export function useAuth() {
  const [currentAuth, setCurrentAuth] = useState(getAuth);

  useEffect(() => {
    const handler = () => setCurrentAuth(getAuth());
    window.addEventListener("authchange", handler);
    window.addEventListener("storage", handler);

    return () => {
      window.removeEventListener("authchange", handler);
      window.removeEventListener("storage", handler);
    };
  }, []);

  return currentAuth;
}
