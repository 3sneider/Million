import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { getOwnersList } from "../../service/ownersService";
import OwnerForm from "./OwnerForm";
import type { Owner } from "../../types/owner";

export default function OwnersPage() {
    const qc = useQueryClient();
    const [showForm, setShowForm] = useState(false);

    const { data, isLoading, isError, error } = useQuery<Owner[]>({
        queryKey: ["owners"],
        queryFn: getOwnersList,
    });

    return (
        <div style={{ display: "grid", gridTemplateColumns: "1fr" , height: "100%" }}>

            <section style={{ padding: 16, overflow: "auto" }}>
                <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 12 }}>
                    <h2>Owners</h2>
                    <button onClick={() => setShowForm((s) => !s)}>
                        {showForm ? "Cerrar" : "Agregar"}
                    </button>
                </div>

                {isLoading && <p>Cargando...</p>}
                {isError && <p style={{ color: "red" }}>{(error as Error)?.message ?? "Error"}</p>}
                {!showForm && (
                    <table style={{ width: "100%", borderCollapse: "collapse" }}>
                        <thead>
                            <tr>
                                <th style={th}>Nombre</th>
                                <th style={th}>Dirección</th>
                                <th style={th}>Cumpleaños</th>
                                <th style={th}>Foto</th>
                            </tr>
                        </thead>
                        <tbody>
                            {data?.map((o) => (
                                <tr key={o.idOwner ?? `${o.name}-${o.birthday}`} style={{ borderTop: "1px solid #eee" }}>
                                    <td style={td}>{o.name}</td>
                                    <td style={td}>{o.address}</td>                                    
                                    <td style={td}>
                                        {o.birthday ? new Date(o.birthday).toLocaleDateString() : "-"}
                                    </td>
                                    <td style={td}>
                                        {o.photo ? (
                                            <a href={o.photo} target="_blank" rel="noreferrer">
                                                Ver
                                            </a>
                                        ) : (
                                            "-"
                                        )}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}               
            </section>

             {showForm && (
                    <section style={{ borderLeft: "1px solid #eee", padding: 16, overflow: "auto" }}>
                        <OwnerForm
                            onSuccess={async () => {
                                await qc.invalidateQueries({ queryKey: ["owners"] });
                                setShowForm(false);
                            }}
                        />
                    </section>
                )}


        </div>
    );
}

const th: React.CSSProperties = { textAlign: "left", padding: 8, background: "#fafafa", borderBottom: "1px solid #eee" };
const td: React.CSSProperties = { padding: 8 };