import {Link, NavLink} from "react-router";
import {ArrowUpRight, AudioLines, Plus} from "lucide-react";
import {useAuth} from "@/features/auth/useAuth.ts";
import {useState} from "react";
import {AuthDialog} from "@/features/auth/AuthDialog.tsx";

export function Header() {
  const auth = useAuth();
  const [authOpen, setAuthOpen] = useState(false);

  return (
    <>
      <header className="site-header">
        <div className="header-inner">
          <Link to="/" className="brand">
            <span className="brand-icon">
              <AudioLines size={24} />
            </span>
            PresetShare<span className="beta">BETA</span>
          </Link>
          <nav>
            <NavLink to="/" end>
              Explore
            </NavLink>
            <NavLink to="/profile">My presets</NavLink>
          </nav>
          <div className="header-actions">
            <Link to="/presets/new" className="primary">
              <Plus size={17} /> New preset
            </Link>
            {auth ? (
              <Link
                to="/profile"
                className="account-button"
                aria-label="Open account"
              >
                {auth.userName.slice(0, 1).toUpperCase()}
              </Link>
            ) : (
              <button className="sign-in" onClick={() => setAuthOpen(true)}>
                Sign in <ArrowUpRight size={15} />
              </button>
            )}
          </div>
        </div>
      </header>
      {authOpen && <AuthDialog onClose={() => setAuthOpen(false)} />}
    </>
  )
}
