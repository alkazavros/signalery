import { useAuth } from "@/features/auth/useAuth";
import {isAdmin} from "@/features/auth/permissions.ts";
import { useState, type ReactNode } from "react";
import { Empty } from "@/shared/ui/Empty";
import { Link } from "react-router";
import { AuthDialog } from "../auth/AuthDialog";

export function RequireAdmin({ children }: { children: ReactNode }) {
  const auth = useAuth();
  const [signIn, setSignIn] = useState(false);
  if (!isAdmin(auth))
    return (
      <main className="page">
        <Empty title="Administrator access required">
          <p>
            {auth
              ? "Your account does not have access to device management."
              : "Sign in with an administrator account to manage the device catalog."}
          </p>
          {!auth && (
            <button className="primary" onClick={() => setSignIn(true)}>
              Sign in
            </button>
          )}{" "}
          <Link className="secondary" to="/profile">
            My account
          </Link>
        </Empty>
        {signIn && <AuthDialog onClose={() => setSignIn(false)} />}
      </main>
    );
  return <>{children}</>;
}
