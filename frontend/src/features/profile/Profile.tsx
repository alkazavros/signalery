import {useEffect, useState} from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { Link } from "react-router";
import {
  Plus,
  LogOut,
  Search,
} from "lucide-react";
import { useAuth } from "../auth/useAuth";
import type {PresetResponse} from "@/schemas/preset.ts";
import {deletePreset, getMyPresets, publishPreset, unpublishPreset} from "@/api/presetsApi.ts";
import { Empty } from "@/shared/ui/Empty";
import { AuthDialog } from "../auth/AuthDialog";
import {setAuth} from "@/api/authStorage.ts";
import { errorMessage } from "@/api/error";
import { Loading } from "@/shared/ui/Loading";
import { Pagination } from "@/shared/ui/Pagination";
import { Modal } from "@/shared/ui/Modal";
import { MyPresetRow } from "./MyPresetRow";
import {isAdmin} from "@/features/auth/permissions.ts";

export function Profile() {
  const auth = useAuth();
  const [authOpen, setAuthOpen] = useState(false);
  const [filter, setFilter] = useState("all");
  const [search, setSearch] = useState("");
  const [timeoutSearch, setTimeoutSearch] = useState("");
  const [page, setPage] = useState(1);
  const [deleting, setDeleting] = useState<PresetResponse | null>(null);
  const client = useQueryClient();

  const myPresetsQuery = useQuery({
    queryKey: ["my-presets", auth?.userId, filter, timeoutSearch, page],
    queryFn: () => getMyPresets({
      search: timeoutSearch,
      isPublished: filter === "all" ? undefined : filter === "published",
      pageNumber: page,
      pageSize: 10,
      sortBy: "LastUpdatedAt",
      sortDescending: true,
    }),
    enabled: !!auth,
  });

  useEffect(() => {
    const timer = setTimeout(() => {
      setTimeoutSearch(search);
      setPage(1);
    }, 300);
    return () => clearTimeout(timer);
  }, [search]);

  const deleteMutation = useMutation({
    mutationFn: deletePreset,

    onSuccess: () => {
      setDeleting(null);
      client.invalidateQueries({ queryKey: ["my-presets"] });
      client.invalidateQueries({ queryKey: ["presets"] });
      client.invalidateQueries({ queryKey: ["preset"] });
    }
  });

  const publicationMutation = useMutation({
    mutationFn: async ({
        id,
        published,
      }: {
      id: string;
      published: boolean;
    }) => (published ? publishPreset(id) : unpublishPreset(id)),

    onSuccess: () => {
      client.invalidateQueries({ queryKey: ["my-presets"] });
      client.invalidateQueries({ queryKey: ["presets"] });
      client.invalidateQueries({ queryKey: ["preset"] });
    },
  });

  const handleTogglePublish = (preset: PresetResponse) => {
    publicationMutation.mutate({
      id: preset.id,
      published: !preset.isPublished,
    })
  }

  const handleDelete = (preset: PresetResponse) => {
    deleteMutation.reset();
    setDeleting(preset);
  }

  if (!auth)
    return (
      <main className="page">
        <div className="page-heading">
          <div className="eyebrow">YOUR PERSONAL COLLECTION</div>
          <h1>
            Make room for your sound<span>.</span>
          </h1>
        </div>
        <Empty title="Your presets, all in one place">
          <p>Sign in to build, organize, and share your signal chains.</p>
          <button className="primary" onClick={() => setAuthOpen(true)}>
            Sign in
          </button>
        </Empty>
        {authOpen && <AuthDialog onClose={() => setAuthOpen(false)} />}
      </main>
    );

  return (
    <main className="page profile-page">
      <div className="profile-heading">
        <div>
          <div className="eyebrow">YOUR PERSONAL COLLECTION</div>
          <h1>
            {auth.userName}
            <span>.</span>
          </h1>
          <p>{auth.email}</p>
        </div>
        <button
          className="secondary"
          onClick={() => {
            setAuth(null);
            client.clear();
          }}
        >
          <LogOut size={15} /> Sign out
        </button>
      </div>
      {isAdmin(auth) && (
        <div className="panel-heading admin-tools">
          <div>
            <h2>Administrator tools</h2>
            <span>Manage the shared device catalog</span>
          </div>

          <Link className="secondary" to="/admin">
            Administration
          </Link>
        </div>
      )}
      <div className="section-title">
        <h2>My presets</h2>
        <Link to="/presets/new" className="primary">
          <Plus size={17} /> New preset
        </Link>
      </div>
      <div className="profile-toolbar">
        <div className="category-tabs">
          {["all", "published", "unpublished"].map((f) => (
            <button
              key={f}
              className={filter === f ? "active" : ""}
              onClick={() => {
                setFilter(f);
                setPage(1);
              }}
            >
              {f[0].toUpperCase() + f.slice(1)}
            </button>
          ))}
        </div>
        <div className="search-input">
          <Search size={17} />
          <input
            aria-label="Search my presets"
            placeholder="Search your presets…"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value);
            }}
          />
        </div>
      </div>
      {publicationMutation.isError && (
        <p className="error" role="alert">
          {errorMessage(publicationMutation.error)}
        </p>
      )}
      {myPresetsQuery.isPending ? (
        <Loading />
      ) : myPresetsQuery.isError ? (
        <Empty title="We couldn’t load your presets">
          <p>{errorMessage(myPresetsQuery.error)}</p>
          <button className="secondary" onClick={() => myPresetsQuery.refetch()}>
            Try again
          </button>
        </Empty>
      ) : myPresetsQuery.data.items.length ? (
        <>
          <div className="my-preset-list">
            {myPresetsQuery.data.items.map((preset) => (
              <MyPresetRow
                key={preset.id}
                preset={preset}
                isPending={publicationMutation.isPending}
                onTogglePublish={handleTogglePublish}
                onDelete={handleDelete}
              />
            ))}
          </div>
          <Pagination data={myPresetsQuery.data} onPage={setPage} />
        </>
      ) : (
        <Empty title="Your next idea starts here">
          <p>
            {search
              ? "No presets match that search."
              : "Build a signal chain and save it to your collection."}
          </p>
          <Link className="primary" to="/presets/new">
            <Plus size={16} /> New preset
          </Link>
        </Empty>
      )}
      {deleting && (
        <Modal title="Delete this preset?" onClose={() => setDeleting(null)}>
          <p className="muted">
            “{deleting.name}” will be permanently removed from your collection.
          </p>
          {deleteMutation.isError && (
            <p className="error">{errorMessage(deleteMutation.error)}</p>
          )}
          <div className="modal-footer">
            <button className="secondary" onClick={() => setDeleting(null)}>
              Cancel
            </button>
            <button
              className="primary"
              disabled={deleteMutation.isPending}
              onClick={() =>
                deleteMutation.mutate(deleting.id)
              }
            >
              {deleteMutation.isPending ? "Deleting…" : "Delete preset"}
            </button>
          </div>
        </Modal>
      )}
      <footer>
        <span>PresetShare / Your sound, thoughtfully arranged.</span>
      </footer>
    </main>
  );
}
