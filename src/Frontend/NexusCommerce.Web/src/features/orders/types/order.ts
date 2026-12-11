export interface Order {
  pedidoId: string
  clienteId: string
  estado: string
  total: number
  fechaCreacionUtc: string
}

export interface OrderLine {
  productoId: string
  nombreProducto: string
  precioUnitario: number
  cantidad: number
  subtotal: number
  talla?: string | null
  color?: string | null
}

export interface ShippingAddress {
  nombre: string
  apellidos: string
  direccion: string
  codigoPostal: string
  ciudad: string
  provincia: string
  telefono: string
}

export interface OrderDetail extends Order {
  lineas: OrderLine[]
  direccionEnvio?: ShippingAddress | null
}
