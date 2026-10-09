import {useEffect} from "react";
import {Link, Route, Routes, useLocation} from "react-router";
import Browse from "@/features/presets/components/Browse.tsx";
import {Profile} from "@/features/profile/Profile.tsx";
import Editor from "./features/editor/Editor";
import {Header} from "@/shared/layout/Header.tsx";
import {RequireAdmin} from "@/features/admin/RequireAdmin.tsx";
import Admin from "@/features/admin/Admin.tsx";
import { AdminDevices } from "./features/admin/AdminDevices";
import { DeviceEditor } from "./features/admin/devices/DeviceEditor";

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
          path="/admin"
          element={
            <RequireAdmin>
              <Admin />
            </RequireAdmin>
          }
        />
        <Route
          path="/admin/devices"
          element={
            <RequireAdmin>
              <AdminDevices />
            </RequireAdmin>
          }
        />
        <Route
          path="/admin/devices/new"
          element={
            <RequireAdmin>
              <DeviceEditor />
            </RequireAdmin>
          }
        />
        <Route
          path="/admin/devices/:id/edit"
          element={
            <RequireAdmin>
              <DeviceEditor />
            </RequireAdmin>
          }
        />
        <Route
          path="*"
          element={
            <div className="page">
              <h1>This signal got lost<span>.</span></h1>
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
