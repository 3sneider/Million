import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { getProperties } from "../../service/propertyService";
import PropertyForm from "./PropertyForm";
import type { Property } from "../../types/property";
import type { OwnerList } from "../../types/owner";

export default function PropertyPage() {
    const qc = useQueryClient();
    const navigate = useNavigate();
    const [showForm, setShowForm] = useState(false);    
    const cachedOwners = sessionStorage.getItem("owners");

    const { data, isLoading, isError, error } = useQuery<Property[]>({
        queryKey: ["property"],
        queryFn: getProperties,
    });

    const getOwnerName = (idToFind : string) => {            
        if (cachedOwners) {    
            const itemList: OwnerList[] = JSON.parse(cachedOwners);
            const foundItem = itemList.find(item => item.idOwner === idToFind);
            return foundItem?.name;
        }
    }    

    const onViewProperty = (id: string) => {
    navigate(`/properties/${id}`);
    };

    return (
        <div style={{ display: "grid", gridTemplateColumns: "1fr" , height: "100%" }}>

            <section style={{ padding: 16, overflow: "auto" }}>
                <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 12 }}>
                    <h2>Properties</h2>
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
                                <th style={th}>Precio</th>
                                <th style={th}>Año</th>
                                <th style={th}>Propietario</th>
                                <th style={th}>Acciones</th>
                            </tr>
                        </thead>
                        <tbody>
                            {data?.map((o) => (
                                <tr key={o.idProperty ?? `${o.name}-${o.year}`} style={{ borderTop: "1px solid #eee" }}>
                                    <td style={td}>{o.name}</td>
                                    <td style={td}>{o.address}</td>
                                    <td style={td}>{o.price}</td>
                                    <td style={td}>{o.codeInternal}</td>
                                    <td style={td}>{getOwnerName(o.idOwner)}</td>                                     
                                    <td style={td}>
                                        <button
                                            style={buttonStyle}
                                            onClick={() => onViewProperty(o.idProperty!)}
                                            >
                                            Ver propiedad
                                            </button>                                        
                                    </td>                                   
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}               
            </section>

             {showForm && (
                    <section style={{ borderLeft: "1px solid #eee", padding: 16, overflow: "auto" }}>
                        <PropertyForm
                            onSuccess={async () => {
                                await qc.invalidateQueries({ queryKey: ["property"] });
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
const buttonStyle: React.CSSProperties = {
  padding: '8px 16px',
  fontSize: '0.9rem',
  fontWeight: 'bold',
  color: 'white',
  backgroundColor: '#3182ce',
  borderRadius: '4px',
  cursor: 'pointer',
  border: 'none',
  transition: 'background-color 0.2s',
};
