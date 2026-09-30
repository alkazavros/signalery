import type {PagedResponse} from "@/schemas/common.ts";
import {ChevronLeft, ChevronRight} from "lucide-react";

export function Pagination({
    data,
    onPage,
  }: {
  data: PagedResponse<unknown>;
  onPage: (page: number) => void;
}) {
  return (
    <div className="pagination">
      <span>
        Page {data.totalPages ? data.pageNumber : 0} of {data.totalPages}
      </span>
      <div>
        <button
          className="icon-button"
          aria-label="Previous page"
          disabled={!data.hasPreviousPage}
          onClick={() => onPage(data.pageNumber - 1)}
        >
          <ChevronLeft size={17} />
        </button>
        <button
          className="icon-button"
          aria-label="Next page"
          disabled={!data.hasNextPage}
          onClick={() => onPage(data.pageNumber + 1)}
        >
          <ChevronRight size={17} />
        </button>
      </div>
    </div>
  );
}
