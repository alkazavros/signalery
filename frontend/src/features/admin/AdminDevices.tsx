import {deleteDevice, getDevices} from "@/api/devicesApi.ts";
import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {deviceTypes, type DeviceResponse} from "@/schemas/device.ts";
import {Link, useLocation} from "react-router";
import { ArrowLeft, Pencil, Plus, Search, Trash2 } from "lucide-react";
import { useAuth } from "../auth/useAuth";
import { Loading } from "@/shared/ui/Loading";
import { Empty } from "@/shared/ui/Empty";
import { errorMessage } from "@/api/error";
import { DeviceIcon } from "../devices/components/DeviceIcon";
import {useEffect, useState} from "react";
import { Pagination } from "@/shared/ui/Pagination";
import { Modal } from "@/shared/ui/Modal";

export function AdminDevices() {

  const auth = useAuth();

  const location = useLocation();
  const [notice, setNotice] = useState<string>(
    location.state?.deviceNotice || "",
  );

  const [search, setSearch] = useState("");
  const [timeoutSearch, setTimeoutSearch] = useState("");
  const [type, setType] = useState("");
  const [page, setPage] = useState(1);
  const [deleting, setDeleting] = useState<DeviceResponse | null>(null);

  useEffect(() => {
    const timer = setTimeout(() => {
      setTimeoutSearch(search);
      setPage(1);
    }, 300);
    return () => clearTimeout(timer);
  }, [search]);

  const client = useQueryClient();
  const deviceCatalog = useQuery({
    queryKey: ["devices", "admin", auth?.userId, timeoutSearch, type, page],
    queryFn: () =>
      getDevices({
        search: timeoutSearch,
        type,
        pageNumber: page,
        pageSize: 12,
        sortBy: "Model",
        sortDescending: false,
      }),
  });

  const deleteMutation = useMutation({
    mutationFn: (id: string) => deleteDevice(id),

    onSuccess: async (_, id) => {
      setDeleting(null);
      setNotice("Device deleted.");

      client.removeQueries({ queryKey: ["device", id] });

      if (page > 1 && deviceCatalog.data?.items.length === 1)
        setPage(page => page - 1);

      await client.invalidateQueries({ queryKey: ["devices"] });
    },
  });

  return (
    <main className="page profile-page">
      <Link to="/admin" className="back-link">
        <ArrowLeft size={15} /> Administration
      </Link>
      <div className="editor-heading">
        <div>
          <div className="eyebrow">ADMINISTRATION</div>
          <h1>
            Manage devices<span>.</span>
          </h1>
          <p>
            Keep the shared catalog and its parameter definitions up to date.
          </p>
        </div>
        <Link className="primary" to="/admin/devices/new">
          <Plus size={17} /> New device
        </Link>
      </div>
      {notice && (
        <div className="notice" role="status">
          {notice}
        </div>
      )}
      <div className="profile-toolbar">
        <div className="search-input">
          <Search size={17} />
          <input
            aria-label="Search devices"
            placeholder="Search devices…"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value);
              setPage(1);
            }}
          />
        </div>
        <label className="sort-label">
          Device type
          <select
            aria-label="Device type filter"
            value={type}
            onChange={(e) => {
              setType(e.target.value);
              setPage(1);
            }}
          >
            <option value="">All types</option>
            {deviceTypes.map((t) => (
              <option key={t}>{t}</option>
            ))}
          </select>
        </label>
      </div>
      {deviceCatalog.isPending ? (
        <Loading />
      ) : deviceCatalog.isError ? (
        <Empty title="Catalog unavailable">
          <p>{errorMessage(deviceCatalog.error)}</p>
          <button className="secondary" onClick={() => deviceCatalog.refetch()}>
            Try again
          </button>
        </Empty>
      ) : deviceCatalog.data.items.length ? (
        <>
          <div className="my-preset-list">
            {deviceCatalog.data.items.map((d) => (
              <div key={d.id} className="my-preset-row">
                <DeviceIcon type={d.type} />
                <div className="my-preset-main">
                  <Link to={`/admin/devices/${d.id}/edit`}>
                    <h3>
                      {d.brand} {d.model}
                    </h3>
                  </Link>
                  <p>{d.description}</p>
                  <div className="tags">
                    <span>{d.type}</span>
                    <span>
                      {d.formFactor.replace(/([a-z])([A-Z])/g, "$1 $2")}
                    </span>
                    <span>{d.parameters.length} parameters</span>
                  </div>
                </div>
                <div className="row-actions">
                  <Link
                    className="icon-button"
                    aria-label={`Edit ${d.brand} ${d.model}`}
                    to={`/admin/devices/${d.id}/edit`}
                  >
                    <Pencil size={16} />
                  </Link>
                  <button
                    className="icon-button"
                    aria-label={`Delete ${d.brand} ${d.model}`}
                    onClick={() => {
                      deleteMutation.reset();
                      setDeleting(d);
                    }}
                  >
                    <Trash2 size={16} />
                  </button>
                </div>
              </div>
            ))}
          </div>
          <Pagination data={deviceCatalog.data} onPage={setPage} />
        </>
      ) : (
        <Empty title="No matching devices">
          <p>Try another search or create a device.</p>
          <Link className="primary" to="/admin/devices/new">
            <Plus size={16} /> New device
          </Link>
        </Empty>
      )}
      {deleting && (
        <Modal
          title="Delete this device?"
          onClose={() => {
            if (!deleteMutation.isPending) setDeleting(null);
          }}
        >
          <p className="muted">
            “{deleting.brand} {deleting.model}” will be permanently removed from
            the catalog. Devices used in presets cannot be deleted.
          </p>
          {deleteMutation.isError && (
            <p className="error" role="alert">
              {errorMessage(deleteMutation.error)}
            </p>
          )}
          <div className="modal-footer">
            <button
              className="secondary"
              disabled={deleteMutation.isPending}
              onClick={() => setDeleting(null)}
            >
              Cancel
            </button>
            <button
              className="primary"
              disabled={deleteMutation.isPending}
              onClick={() => deleteMutation.mutate(deleting.id)}
            >
              {deleteMutation.isPending ? "Deleting…" : "Delete device"}
            </button>
          </div>
        </Modal>
      )}
      <footer>
        <span>PresetShare / Your sound, thoughtfully arranged.</span>
      </footer>
    </main>
  )
}
