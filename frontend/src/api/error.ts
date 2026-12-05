import axios from "axios";

export function errorMessage(error: unknown): string {
  if (axios.isAxiosError(error))
    return (
      error.response?.data?.detail ||
      error.response?.data?.message ||
      error.message
    );
  return error instanceof Error
    ? error.message
    : "Something went wrong. Please try again.";
}
