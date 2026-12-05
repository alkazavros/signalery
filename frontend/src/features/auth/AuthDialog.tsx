import {useState} from "react";
import {setAuth} from "@/api/authStorage.ts";
import {useMutation, useQueryClient } from "@tanstack/react-query";
import {useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {type LoginRequest, type RegisterRequest, registerRequestSchema, loginRequestSchema} from "@/schemas/auth.ts";
import {login, register} from "@/api/authApi.ts";
import {Modal} from "@/shared/ui/Modal.tsx";
import {errorMessage} from "@/api/error.ts";

export function AuthDialog({ onClose }: { onClose: () => void }) {
  const [mode, setMode] = useState<"login" | "register">("login");
  const queryClient = useQueryClient();

  const form = useForm<{
    email: string;
    password: string;
    userName?: string }>({
    resolver: zodResolver(mode === "login" ? loginRequestSchema : registerRequestSchema),
  });

  const mutation = useMutation({

    mutationFn: (data: {
      email: string;
      password: string;
      userName?: string;
    }) => mode === "login" ? login(data as LoginRequest) : register(data as RegisterRequest),

    onSuccess: (auth) => {
      setAuth(auth);
      queryClient.clear();
      onClose();
    },
  });

  return (
    <Modal
      title={
        mode === "login" ? "Welcome back" : "Create your account"
      }
      onClose={onClose}
    >

      <form
        className="form-stack"
        onSubmit={form.handleSubmit((data) => mutation.mutate(data))}
      >
        {mode === "register" && (
          <label>
            Username
            <input autoComplete="username" {...form.register("userName")} />
            <span className="field-error">
                {form.formState.errors.userName?.message}
            </span>
          </label>
        )}
        <label>
          Email
          <input
            type="email"
            autoComplete="email"
            {...form.register("email")}
          />
          <span className="field-error">
              {form.formState.errors.email?.message}
          </span>
        </label>
        <label>
          Password
          <input
            type="password"
            autoComplete={
              mode === "login" ? "current-password" : "new-password"
            }
            {...form.register("password")}
          />
          <span className="field-error">
              {form.formState.errors.password?.message}
            </span>
        </label>
        {mutation.isError && (
          <p className="error" role="alert">
            {errorMessage(mutation.error)}
          </p>
        )}
        <button className="primary" disabled={mutation.isPending}>
          {mutation.isPending
            ? "Please wait…"
            : mode === "login"
              ? "Sign in"
              : "Create account"}
        </button>
        <button
          className="text-link"
          type="button"
          onClick={() => {
            setMode(mode === "login" ? "register" : "login");
            form.clearErrors();
            mutation.reset();
          }}
        >
          {mode === "login"
            ? "New here? Create an account"
            : "Already have an account? Sign in"}
        </button>
      </form>

    </Modal>
  );
}
