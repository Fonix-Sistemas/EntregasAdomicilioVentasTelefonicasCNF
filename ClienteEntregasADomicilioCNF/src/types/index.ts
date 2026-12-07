import * as v from 'valibot';

const isValidYYYYMMDD = (dateString: string): boolean => {
  const regex = /^\d{4}-\d{2}-\d{2}$/;
  if (!regex.test(dateString)) {
    return false;
  }
  const date = new Date(dateString);
  const [year, month, day] = dateString.split('-').map(Number);
  return (
    date.getFullYear() === year &&
    date.getMonth() === month - 1 &&
    date.getDate() === day
  );
};

const encuestaSchema = v.object({
    id: v.optional(v.number()),
    titulo: v.pipe(v.string(), v.minLength(1, 'Titulo es requerido')),
    descripcion: v.pipe(v.string(), v.minLength(1, 'Descripcion es requerida')),
    fechaInicio: v.pipe(
        v.date('La fecha de inicio es requerida'),
    ),
    fechaFin: v.pipe(
       v.date('La fecha fin es requerida')
    ),
    fechaCreacion: v.optional(v.pipe(v.date())),
    activa: v.optional(v.boolean())
});

export const encuestaRequestShema = v.omit(encuestaSchema, ['id','fechaCreacion','activa']);

export type Encuesta = v.InferInput<typeof encuestaSchema>;
export type EncuestaRequest = v.InferInput<typeof encuestaRequestShema>;

const authSchema = v.object({
  username:v.pipe(v.string(),v.minLength(1, 'El usuario es obligatorio')),
  password:v.pipe(v.string(),v.minLength(1, 'La contraseña es obligatoria')),
  id_usuario:v.number(),
  usuario:v.string(),
  id_perfil:v.number(),
  nombre:v.string(),
  token:v.string(),
});

export const loginSchema = v.pick(authSchema, ['username','password']);
const usuarioSchema = v.omit(authSchema, ['username','password']);

export type AuthForm = v.InferInput<typeof loginSchema>;
export type Usuario = v.InferInput<typeof usuarioSchema>;

const FormasPagoPedido=v.object({
  id_folio_forma_pago:v.string(),
    monto:v.number(),
    tipo:v.string(),
    descPlan:v.string(),
    id_forma_pago:v.number(),
    nc_comision:v.string(),
    es_bono:v.string()
});


const pedidoSchema = v.object({
  pedido: v.string(),
  fecha_pedido: v.string(),
  fecha_prometida: v.string(),
  daf: v.string(),
  nombre: v.string(),
  total_unidades: v.number(),
  total_a_facturar: v.string(),
  condicion_pago: v.number(),
  uso_cfdi: v.string(),
  forma_pago: v.string(),
  fecha_entrega: v.optional(v.nullable(v.date())),
  chofer: v.optional(v.nullable(v.pipe(v.string(),v.minLength(1, 'El chofer es obligatorio')))),
  estatus:v.pipe(v.string(),v.minLength(1, 'El estatus es obligatorio')),
  rubro: v.string(),
  descripcionfp: v.string(),
  /* efectivo:v.optional(v.nullable(v.pipe(v.string()))),
  nota_credito:v.optional(v.boolean()),
  deposito:v.optional(v.boolean()),
  bono:v.optional(v.boolean()), */
  idcp:v.pipe(v.string(),v.minLength(1, 'la condicion de pago es obligatorio')),
  usuario: v.string(),
  //formasPagoL: v.array(FormasPagoPedido),
});


/*const ListformaPagoPedido=v.object({
  idx:v.string(),
  clave:v.string(),
  monto:v.number(),
  tipo:v.string()
});*/
const ListformaPagoPedido=v.object({
  id_folio_forma_pago:v.string(),
    monto:v.number(),
    tipo:v.string(),
    descPlan:v.string(),
    id_forma_pago:v.number()
});
const fppedidoSchema = v.object({
  pedido: v.string(),
  total_a_facturar: v.number(),  
  forma_pago: v.string(),
  ListMetodoPago: v.optional(v.nullable(v.array(ListformaPagoPedido))), //  ListMetodoPago: v.optional(v.nullable(v.array(ListformaPagoPedido))),
  usuario:v.optional(v.nullable(v.string())),
  estatus: v.optional(v.nullable(v.string())),
  rubro:v.string(),
});



const pedidoReporteSchema = v.object({
  pedido: v.string(),
  fecha_pedido: v.string(),
  fecha_prometida: v.string(),
  daf: v.string(),
  nombre: v.string(),
  total_unidades: v.number(),
  total_a_facturar: v.number(),
  condicion_pago: v.number(),
  uso_cfdi: v.string(),
  forma_pago: v.string(),
  fecha_entrega: v.optional(v.nullable(v.date())),
  chofer: v.optional(v.nullable(v.pipe(v.string(),v.minLength(1, 'El chofer es obligatorio')))),
  estatus:v.pipe(v.string(),v.minLength(1, 'El estatus es obligatorio')),
  descripcionfp: v.string(),
  idcp:v.pipe(v.string(),v.minLength(1, 'la condicion de pago es obligatorio')),
  usuario: v.string(),
  id_programacion:v.number(),
  formasPagoL: v.array(FormasPagoPedido),
  rubro:v.string()
});


export const pedidoRequestSchema = v.pick(pedidoSchema, ['pedido','forma_pago','fecha_entrega','chofer','estatus','total_a_facturar','rubro']); //,'idcp'
export const pedidoRequestSchemaFP = v.pick(pedidoSchema, ['pedido','forma_pago','fecha_entrega','chofer','estatus','total_a_facturar','usuario']); //,'idcp'   ,'efectivo','nota_credito','deposito','bono',
export type Pedido = v.InferInput<typeof pedidoSchema>;
export type PedidoForm = v.InferInput<typeof pedidoRequestSchema>;
export type PedidoFormFP = v.InferInput<typeof pedidoRequestSchemaFP>;
export const formapagoRequestSchema = v.pick(fppedidoSchema, ['pedido','forma_pago','total_a_facturar','ListMetodoPago','usuario','rubro']);
export type FormaPagoPedidoForm = v.InferInput<typeof formapagoRequestSchema>;
export type PedidoReporte = v.InferInput<typeof pedidoReporteSchema>;

const ChoferSchema = v.object({
  empleado:v.string(),
  nombre:v.string(),
  
});

export type Chofer = v.InferInput<typeof ChoferSchema>;

const SolicitudesNCSchema = v.object({
  id: v.number(),                           // int
  descPlan: v.string(),
  monto: v.optional(v.number()),             
});

const NotaCreditoSchema = v.object({
  documento: v.string(),                           // int
  aplicacion: v.string(),
  monto: v.optional(v.number()),             
});

const FormaPagoPedidoSchema = v.object({                          // int
  tipo: v.string(),
  monto: v.optional(v.number()),             
});

export type SolicitudesNC = v.InferInput<typeof SolicitudesNCSchema>;
export type NotaCreditoDAF = v.InferInput<typeof NotaCreditoSchema>;
export type FormaPagoPedido= v.InferInput<typeof FormaPagoPedidoSchema>;
