import {useQuery,} from "@tanstack/react-query";
import {Link, useParams} from "react-router";
import {useAuth} from "../auth/useAuth";
import {getPresetById} from "@/api/presetsApi.ts";
import {Loading} from "@/shared/ui/Loading.tsx";
import {Empty} from "@/shared/ui/Empty.tsx";
import {errorMessage} from "@/api/error";
import { EditorForm } from "./EditorForm";

export default function Editor() {
  const { id } = useParams();
  const auth = useAuth();

  const query = useQuery({
    queryKey: ["preset", id, auth?.userId],
    queryFn: () => getPresetById(id!),
    enabled: !!id,
  });

  if (id && query.isPending)
    return (
      <main className="page">
        <Loading />
      </main>
    );

  if (query.isError)
    return (
      <main className="page">
        <Empty title="Preset unavailable">
          <p>{errorMessage(query.error)}</p>
          <Link className="secondary" to="/">
            Back to explore
          </Link>
        </Empty>
      </main>
    );

  return <EditorForm key={id || "new"} preset={query.data} />;
}


