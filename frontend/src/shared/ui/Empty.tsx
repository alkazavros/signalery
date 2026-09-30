import type {ReactNode} from "react";
import {AudioLines} from "lucide-react";

export function Empty({
    title,
    children,
  }: {
  title: string;
  children?: ReactNode;
}) {
  return (
    <div className="empty">
      <AudioLines size={32} />
      <h3>{title}</h3>
      {children}
    </div>
  );
}
