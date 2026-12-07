import * as yup from 'yup';

export const formasPagoPedidoSchema = yup.object({
  id_folio_forma_pago: yup.string(),
  tipo: yup.string(),
  descPlan: yup.string(),
  monto: yup.number().required('El monto debe ser un número'),
  id_forma_pago: yup.number(),
});

export const pedidoReporteSchema = yup.object({
  pedido: yup.string(),
  fecha_pedido: yup.string(),
  fecha_prometida: yup.string(),
  daf: yup.string(),
  nombre: yup.string(),
  total_a_facturar: yup.number(),
  uso_cfdi: yup.string(),
  forma_pago: yup.string(),
  tipo_pago: yup.string(),
  descripcionfp: yup.string(),
  usuario: yup.string(),
  // Campos numéricos
  total_unidades: yup.number(),
  condicion_pago: yup.string(),
  id_programacion: yup.number(),

  // Campo con validación de longitud (string)
  estatus: yup.string(),
  idcp: yup.string(),
  // Campo opcional, nullable (puede ser null), y tipo date
  fecha_entrega: yup.date().nullable().optional(),

  // Campo opcional, nullable, con validación de longitud
  chofer: yup.string(),
  // Array
  formasPagoL: yup.array(formasPagoPedidoSchema),
  totalFormasPago: yup.number(), // Asegúrate de que FormasPagoPedido esté definido como un esquema de Yup
  rubro:yup.string()
});


export const pedidoFormSchema = pedidoReporteSchema.pick([
    "pedido",
    "total_a_facturar",
    "condicion_pago",
    "rubro"])

const metodosPagoSchema = pedidoReporteSchema.pick([
  "id_programacion",
]).shape({
  clave:yup.string(),
  monto:yup.number(),
  tipo: yup.string(),
  id_folio_forma_pago: yup.string(),
  usuario_solicita: yup.string(),
  id_forma_pago:yup.number().nullable()
});

const formasPagoListSchema = yup.object({
  formasPagoLista: yup.array(metodosPagoSchema)
})

export type PedidoFullReporte = yup.InferType<typeof pedidoReporteSchema>
export type PedidoForm = yup.InferType<typeof pedidoFormSchema>
export type MetodoPago = yup.InferType<typeof metodosPagoSchema>
export type FormaPagoList = yup.InferType<typeof formasPagoListSchema>

