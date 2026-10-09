import { ArrowLeft, SlidersHorizontal } from "lucide-react";
import { Link } from "react-router";

export default function Admin() {
  return (
    <main className="page">
      <Link to="/profile" className="back-link">
        <ArrowLeft size={15} /> My account
      </Link>
      <div className="editor-heading">
        <div>
          <div className="eyebrow">ADMINISTRATION</div>
          <h1>
            Device catalog<span>.</span>
          </h1>
          <p>Create and maintain the devices available in signal chains.</p>
        </div>
      </div>
      <section className="parameter-panel">
        <div className="panel-heading">
          <h2>Device management</h2>
          <Link className="primary" to="/admin/devices">
            <SlidersHorizontal size={17} /> Manage devices
          </Link>
        </div>
        <p className="admin-description muted">
          Add devices and define their controls. The API protects devices that
          are already used in presets from modification.
        </p>
      </section>
      <footer>
        <span>PresetShare / Your sound, thoughtfully arranged.</span>
      </footer>
    </main>
  );
}
