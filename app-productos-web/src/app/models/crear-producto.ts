export interface CrearProducto {
  nombre: string;
  precio: number;
  stock: number;
}

//el id lo genera la base de datos, por eso no se incluye en la interfaz CrearProducto.