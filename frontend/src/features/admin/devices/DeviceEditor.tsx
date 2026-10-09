import { useQuery } from "@tanstack/react-query";
import {Link, useParams } from "react-router";
import {getDeviceById} from "@/api/devicesApi.ts";
import { Loading } from "@/shared/ui/Loading";
import { Empty } from "@/shared/ui/Empty";
import { errorMessage } from "@/api/error";
import {DeviceForm} from "@/features/admin/devices/DeviceForm.tsx";

export function DeviceEditor() {
  const { id } = useParams();

  const device = useQuery({
    queryKey: ["device", id],
    queryFn: () => getDeviceById(id!),
    enabled: !!id,
  });

  if (id && device.isPending)
    return (
      <main className="page">
        <Loading />
      </main>
    );

  if (device.isError)
    return (
      <main className="page">
        <Empty title="Device unavailable">
          <p>{errorMessage(device.error)}</p>
          <button className="secondary" onClick={() => device.refetch()}>
            Try again
          </button>{" "}
          <Link className="secondary" to="/admin/devices">
            Back to devices
          </Link>
        </Empty>
      </main>
    );

  return <DeviceForm key={id || "new"} device={device.data} />;
}
