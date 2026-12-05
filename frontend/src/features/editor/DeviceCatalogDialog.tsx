import { getDevices } from "@/api/devicesApi";
import {deviceTypes, formFactors, type DeviceResponse} from "@/schemas/device.ts";
import { Empty } from "@/shared/ui/Empty";
import { Loading } from "@/shared/ui/Loading";
import { Modal } from "@/shared/ui/Modal";
import { useQuery } from "@tanstack/react-query";
import {Check, Plus, Search} from "lucide-react";
import {useEffect, useState} from "react";
import {errorMessage} from "@/api/error.ts";
import { DeviceBlock } from "../devices/components/DeviceBlock";
import {Pagination} from "@/shared/ui/Pagination.tsx";

export default function DeviceCatalogDialog({
    onClose,
    onAdd,
  }: {
  onClose: () => void;
  onAdd: (device: DeviceResponse) => void;
}) {
  const [search, setSearch] = useState("");
  const [timeoutSearch, setTimeoutSearch] = useState("");
  const [type, setType] = useState("");
  const [brand, setBrand] = useState("");
  const [factor, setFactor] = useState("");
  const [page, setPage] = useState(1);
  const [added, setAdded] = useState<string[]>([]);

  const q = useQuery({
    queryKey: ["devices", { timeoutSearch, type, brand, factor, page }],
    queryFn: () =>
      getDevices({
        search: timeoutSearch,
        type,
        brand,
        formFactor: factor,
        pageNumber: page,
        pageSize: 6,
        sortBy: "Model",
        sortDescending: false,
      }),
  });

  useEffect(() => {
    const timer = setTimeout(() => {
      setTimeoutSearch(search);
      setPage(1);
    }, 300);
    return () => clearTimeout(timer);
  }, [search]);

  return (
    <Modal wide title="Find your next device" onClose={onClose}>
      <p className="catalog-intro">
        Choose a device to add it to the end of your signal chain.
      </p>
      <div className="catalog-layout">
        <aside>
          <span className="eyebrow">DEVICE TYPE</span>
          {["", ...deviceTypes].map((t) => (
            <button
              key={t}
              className={type === t ? "active" : ""}
              onClick={() => {
                setType(t);
                setPage(1);
              }}
            >
              {t || "All devices"}
            </button>
          ))}
        </aside>
        <div className="catalog-main">
          <div className="search-input">
            <Search size={17} />
            <input
              autoFocus
              placeholder="Search devices…"
              aria-label="Search devices"
              value={search}
              onChange={(e) => {
                setSearch(e.target.value);
              }}
            />
          </div>
          <div className="catalog-filters">
            <label>
              Brand
              <input
                placeholder="All brands"
                value={brand}
                onChange={(e) => {
                  setBrand(e.target.value);
                  setPage(1);
                }}
              />
            </label>
            <label>
              Form factor
              <select
                value={factor}
                onChange={(e) => {
                  setFactor(e.target.value);
                  setPage(1);
                }}
              >
                <option value="">All formats</option>
                {formFactors.map((f) => (
                  <option key={f} value={f}>
                    {f.replace(/([a-z])([A-Z])/g, "$1 $2")}
                  </option>
                ))}
              </select>
            </label>
          </div>
          {q.isPending ? (
            <Loading />
          ) : q.isError ? (
            <Empty title="Device catalog unavailable">
              <p>{errorMessage(q.error)}</p>
              <button className="secondary" onClick={() => q.refetch()}>
                Try again
              </button>
            </Empty>
          ) : (
            <>
              <div className="catalog-grid">
                {q.data.items.map((d) => (
                  <button
                    key={d.id}
                    className="catalog-device"
                    onClick={() => {
                      onAdd(d);
                      setAdded((a) => [...a, d.id]);
                    }}
                  >
                    <DeviceBlock device={d} />
                    <div>
                      <span>{d.type}</span>
                      <h3>
                        {d.brand} {d.model}
                      </h3>
                      <p>{d.description}</p>
                    </div>
                    <span className="add-indicator">
                      {added.includes(d.id) ? (
                        <Check size={18} />
                      ) : (
                        <Plus size={18} />
                      )}
                    </span>
                  </button>
                ))}
              </div>
              {!q.data.items.length && (
                <Empty title="No matching devices">
                  <p>Try another search or device type.</p>
                </Empty>
              )}
              <Pagination data={q.data} onPage={setPage} />
            </>
          )}
        </div>
      </div>
      <div className="modal-footer">
        <span role="status">
          {added.length
            ? `${added.length} device${added.length === 1 ? "" : "s"} added to your chain`
            : "Each device starts with its default settings."}
        </span>
        <button className="primary" onClick={onClose}>
          Done
        </button>
      </div>
    </Modal>
  );
}
