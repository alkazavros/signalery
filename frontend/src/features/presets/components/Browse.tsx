import { useQuery } from "@tanstack/react-query";
import {useCallback, useEffect, useRef, useState} from "react";
import {Link, useSearchParams } from "react-router";
import {getPublicPresets} from "@/api/presetsApi.ts";
import {getDevices} from "@/api/devicesApi.ts";
import { ArrowUpRight, LayoutGrid, List, Search, SlidersHorizontal, X } from "lucide-react";
import { PresetCatalogHero } from "./PresetCatalogHero";
import { Loading } from "@/shared/ui/Loading";
import { Empty } from "@/shared/ui/Empty";
import { errorMessage } from "@/api/error";
import { PresetCard } from "./PresetCard";
import { Pagination } from "@/shared/ui/Pagination";

export default function Browse() {
  const [params, setParams] = useSearchParams();
  const [search, setSearch] = useState(params.get("search") || "");
  const searchRef = useRef<HTMLInputElement>(null);

  useEffect(() => {
    const shortcut = (event: KeyboardEvent) => {
      if (
        event.key === "/" &&
        !(event.target instanceof HTMLInputElement) &&
        !(event.target instanceof HTMLTextAreaElement)
      ) {
        event.preventDefault();
        searchRef.current?.focus();
      }
    };
    window.addEventListener("keydown", shortcut);
    return () => window.removeEventListener("keydown", shortcut);
  }, []);

  const [filtersOpen, setFiltersOpen] = useState(false);
  const [view, setView] = useState<"grid" | "list">("grid");

  const pageNumber = Math.max(1, Math.floor(Number(params.get("page")) || 1));
  const tag = params.get("tag") || "";
  const deviceId = params.get("deviceId") || "";
  const sortParam = params.get("sort") || "";
  const searchParam = params.get("search") || "";

  const sortBy = ["Name", "CreatedAt", "LastUpdatedAt"].includes(sortParam)
    ? sortParam
    : "LastUpdatedAt";

  const updateSearchParameters = useCallback(
    (key: string, value: string) =>
      setParams((prev) => {

        const nextParams = new URLSearchParams(prev);

        if (value) nextParams.set(key, value);
        else nextParams.delete(key);

        if (key !== "page") nextParams.delete("page");
        return nextParams;
      }),
    [setParams]
  );

  useEffect(() => {
    const timer = setTimeout(() => {
      if (search !== searchParam) updateSearchParameters("search", search);
    }, 300);
    return () => clearTimeout(timer);
  }, [search, searchParam, updateSearchParameters]);

  const publicPresetsQuery = useQuery({
    queryKey: ["presets", params.toString()],
    queryFn: () =>
      getPublicPresets({
        search: params.get("search") || "",
        tag,
        deviceId,
        userId: params.get("userId") || "",
        sortBy,
        sortDescending: sortBy !== "Name",
        pageNumber,
        pageSize: 9,
      }),
  });

  const deviceCatalog = useQuery({
    queryKey: ["devices", "filter"],
    queryFn: () => getDevices({ pageSize: 50 }),
    enabled: filtersOpen,
  });

  return (
    <main className="page browse-page">
      <div className="page-heading">
        <div className="eyebrow">
          <span /> A COMMUNITY OF SIGNAL EXPLORERS
        </div>
        <div className="heading-row">
          <div>
            <h1>
              Find your next signal<span>.</span>
            </h1>
            <p>Good tones start with a great chain. Find one. Make it yours.</p>
          </div>
          <Link to="/presets/new" className="text-link">
            Build from scratch <ArrowUpRight size={18} />
          </Link>
        </div>
      </div>
      <PresetCatalogHero updateSearchParameters={updateSearchParameters} />
      <section className="preset-section">
        <div className="section-title">
          <div>
            <h2>Explore presets</h2>
            <span className="count">{publicPresetsQuery.data?.totalCount ?? "—"}</span>
          </div>
          <div className="view-toggle">
            <button
              aria-label="Grid view"
              aria-pressed={view === "grid"}
              className={view === "grid" ? "active" : ""}
              onClick={() => setView("grid")}
            >
              <LayoutGrid size={17} />
            </button>
            <button
              aria-label="List view"
              aria-pressed={view === "list"}
              className={view === "list" ? "active" : ""}
              onClick={() => setView("list")}
            >
              <List size={19} />
            </button>
          </div>
        </div>
        <div className="search-row">
          <div className="search-input">
            <Search size={18} />
            <input
              aria-label="Search presets"
              ref={searchRef}
              placeholder="Search for your next tone…"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
            {search && (
              <button aria-label="Clear search" onClick={() => setSearch("")}>
                <X size={16} />
              </button>
            )}
            <kbd>/</kbd>
          </div>
          <button
            className={`secondary ${filtersOpen || deviceId ? "chosen" : ""}`}
            onClick={() => setFiltersOpen(!filtersOpen)}
          >
            <SlidersHorizontal size={16} /> Filters
            {deviceId && <span className="filter-dot" />}
          </button>
          <label className="sort-label">
            Sort by{" "}
            <select
              aria-label="Sort presets"
              value={sortBy}
              onChange={(e) => updateSearchParameters("sort", e.target.value)}
            >
              <option value="LastUpdatedAt">Last updated</option>
              <option value="CreatedAt">Date created</option>
              <option value="Name">Name</option>
            </select>
          </label>
        </div>
        {filtersOpen && (
          <div className="filter-panel">
            <label>
              Device
              <select
                value={deviceId}
                onChange={(e) => updateSearchParameters("deviceId", e.target.value)}
              >
                <option value="">All devices</option>
                {deviceCatalog.data?.items.map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.brand} {d.model}
                  </option>
                ))}
              </select>
            </label>
            <label>
              Custom tag
              <input
                placeholder="Filter by tag"
                value={tag}
                onChange={(e) => updateSearchParameters("tag", e.target.value)}
              />
            </label>
            <button
              className="text-link"
              onClick={() => {
                setParams({});
                setSearch("");
              }}
            >
              Reset filters
            </button>
          </div>
        )}
        <div className="category-tabs">
          {[
            "",
            "clean",
            "ambient",
            "blues",
            "rock",
            "shoegaze",
            "overdrive",
          ].map((t) => (
            <button
              key={t}
              className={tag === t ? "active" : ""}
              onClick={() => updateSearchParameters("tag", t)}
            >
              {t ? `${t[0].toUpperCase()}${t.slice(1)}` : "All presets"}
            </button>
          ))}
          {tag &&
            ![
              "clean",
              "ambient",
              "blues",
              "rock",
              "shoegaze",
              "overdrive",
            ].includes(tag) && (
              <button className="active" onClick={() => updateSearchParameters("tag", "")}>
                {tag} <X size={13} />
              </button>
            )}
        </div>
        {params.get("userId") && (
          <div className="notice">
            Showing this creator’s public presets.
            <button className="text-link" onClick={() => updateSearchParameters("userId", "")}>
              Show everyone
            </button>
          </div>
        )}
        {publicPresetsQuery.isPending ? (
          <Loading />
        ) : publicPresetsQuery.isError ? (
          <Empty title="We couldn’t load the presets">
            <p>{errorMessage(publicPresetsQuery.error)}</p>
            <button className="secondary" onClick={() => publicPresetsQuery.refetch()}>
              Try again
            </button>
          </Empty>
        ) : publicPresetsQuery.data.items.length ? (
          <>
            <div
              className={`preset-grid ${view === "list" ? "list-view" : ""}`}
            >
              {publicPresetsQuery.data.items.map((p) => (
                <PresetCard key={p.id} preset={p} list={view === "list"} />
              ))}
            </div>
            <Pagination
              data={publicPresetsQuery.data}
              onPage={(p) => updateSearchParameters("page", String(p))}
            />
          </>
        ) : (
          <Empty title="No signals here yet">
            <p>Try a different search or clear your filters.</p>
            <button
              className="secondary"
              onClick={() => {
                setSearch("");
                setParams({});
              }}
            >
              Clear filters
            </button>
          </Empty>
        )}
      </section>
      <footer>
        <span className="footer-brand">
          PresetShare <span> / </span> Made for the signal.
        </span>
        <span>Explore. Experiment. Make it yours.</span>
      </footer>
    </main>
  );
}
