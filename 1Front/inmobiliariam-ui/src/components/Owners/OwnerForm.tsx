import { useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { createOwner } from "../../service/ownersService";
import "../../assets/css/Form.css";

const schema = z.object({
  name: z.string().min(2, "Nombre muy corto"),
  address: z.string().min(3, "Dirección inválida"),
  photo: z.string().url("Debe ser una URL válida").or(z.literal("").transform(() => "")),
  birthday: z.string().min(1, "Fecha requerida"),
});

type FormValues = z.infer<typeof schema>;

export default function OwnerForm({ onSuccess }: { onSuccess: () => void }) {
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<FormValues>({
    resolver: zodResolver(schema),
  });

  const mutation = useMutation({
    mutationFn: createOwner,
    onSuccess: () => onSuccess(),
  });

  const onSubmit = (values: FormValues) => {
    const iso = new Date(values.birthday).toISOString();
    mutation.mutate({ ...values, birthday: iso });
  };

  return (
    <form className="form-container" onSubmit={handleSubmit(onSubmit)} style={{ display: "grid", gap: 12 }}>
      <h3>Nuevo Owner</h3>

      <label>
        Nombre
        <input type="text" {...register("name")} />
        {errors.name && <span className="error-message" style={err}>{errors.name.message}</span>}
      </label>

      <label>
        Dirección
        <input type="text" {...register("address")} />
        {errors.address && <span className="error-message" style={err}>{errors.address.message}</span>}
      </label>

      <label>
        Foto (URL)
        <input type="text" {...register("photo")} />
        {errors.photo && <span className="error-message" style={err}>{errors.photo.message}</span>}
      </label>

      <label>
        Cumpleaños
        <input type="date" {...register("birthday")} />
        {errors.birthday && <span className="error-message" style={err}>{errors.birthday.message}</span>}
      </label>

      <button type="submit" disabled={isSubmitting || mutation.isPending}>
        {mutation.isPending ? "Guardando..." : "Guardar"}
      </button>

      {mutation.isError && (
        <p className="mutation-error" style={{ color: "red" }}>
          {(mutation.error as Error)?.message ?? "Error al guardar"}
        </p>
      )}
    </form>
  );
}

const err: React.CSSProperties = { color: "crimson", display: "block" };
