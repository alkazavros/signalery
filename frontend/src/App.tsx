import {useEffect} from "react";
import {Link, Route, Routes, useLocation} from "react-router";
import Browse from "@/features/presets/components/Browse.tsx";
import {Profile} from "@/features/profile/Profile.tsx";
import Editor from "./features/editor/Editor";
import {Header} from "@/shared/layout/Header.tsx";

export function App(){
  const location = useLocation();

  useEffect(() => {
    window.scrollTo(0, 0);
  }, [location.pathname]);

  return(
    <>
      <Header />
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
    </>
  );
}
