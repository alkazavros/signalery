import {useAuth} from "@/features/auth/useAuth.ts";
import {useEffect, useState} from "react";
import {ArrowUpRight, AudioLines, Plus} from "lucide-react";
import {Link, NavLink, Route, Routes, useLocation} from "react-router";
import {AuthDialog} from "@/features/auth/AuthDialog.tsx";
import Browse from "@/features/presets/components/Browse.tsx";
import {Profile} from "@/features/profile/Profile.tsx";
import Editor from "./features/editor/Editor";

export function App(){
  const location = useLocation();
  const auth = useAuth();
  const [authOpen, setAuthOpen] = useState(false);
  useEffect(() => {
    window.scrollTo(0, 0);
  }, [location.pathname]);

  return(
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
      <Routes>
        <Route path="/" element={<Browse />} />
        <Route path="/presets/new" element={<Editor />} />
        <Route path="/presets/:id/edit" element={<Editor />} />
        <Route path="/profile" element={<Profile />} />
        <Route
          path="*"
          element={
            <div className="page">
              <h1>This signal got lost.</h1>
              <Link className="secondary" to="/">
                Back to explore
              </Link>
            </div>
          }
        />
      </Routes>
      {authOpen && <AuthDialog onClose={() => setAuthOpen(false)} />}
    </>
  );
}
