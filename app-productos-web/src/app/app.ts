import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Producto } from './models/producto';
import { CrearProducto } from './models/crear-producto';
import { ActualizarProducto } from './models/actualizar-producto';
import { ProductosService } from './services/productos.service';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  readonly productos = signal<Producto[]>([]);
  readonly cargando = signal(false);
  readonly mensaje = signal('');

  readonly idEditando = signal<number | null>(null);

  productoFormulario: CrearProducto = {
    nombre: '',
    precio: 0,
    stock: 0
  };

  private readonly productosService =
    inject(ProductosService);

  ngOnInit(): void {
    this.cargarProductos();
  }


  cargarProductos(): void {

    this.cargando.set(true);

    this.productosService
      .obtenerTodos()
      .subscribe({

        next: (productos) => {
          this.productos.set(productos);
          this.cargando.set(false);
        },

        error: (error) => {
          console.error(
            'Error obteniendo productos',
            error
          );

          this.cargando.set(false);
        }

      });
  }


  guardarProducto(): void {

    if (this.idEditando() === null) {
      this.crearProducto();
    } else {
      this.actualizarProducto();
    }
  }


  crearProducto(): void {

    this.productosService
      .crear(this.productoFormulario)
      .subscribe({

        next: (producto) => {

          this.productos.update(productos => [
            ...productos,
            producto
          ]);

          this.limpiarFormulario();

          this.mensaje.set(
            'Producto creado correctamente'
          );
        },

        error: (error) => {

          console.error(
            'Error creando producto',
            error
          );

          this.mensaje.set(
            'No fue posible crear el producto'
          );
        }

      });
  }


  editarProducto(producto: Producto): void {

    this.idEditando.set(producto.id);

    this.productoFormulario = {
      nombre: producto.nombre,
      precio: producto.precio,
      stock: producto.stock
    };

    this.mensaje.set('');
  }


  actualizarProducto(): void {

    const id = this.idEditando();

    if (id === null) {
      return;
    }

    const producto: ActualizarProducto = {
      nombre: this.productoFormulario.nombre,
      precio: this.productoFormulario.precio,
      stock: this.productoFormulario.stock
    };

    this.productosService
      .actualizar(id, producto)
      .subscribe({

        next: (productoActualizado) => {

          this.productos.update(productos =>
            productos.map(producto =>
              producto.id === productoActualizado.id
                ? productoActualizado
                : producto
            )
          );

          this.limpiarFormulario();

          this.mensaje.set(
            'Producto actualizado correctamente'
          );
        },

        error: (error) => {

          console.error(
            'Error actualizando producto',
            error
          );

          this.mensaje.set(
            'No fue posible actualizar el producto'
          );
        }

      });
  }


  eliminarProducto(producto: Producto): void {

    const confirmado = confirm(
      `¿Deseas eliminar "${producto.nombre}"?`
    );

    if (!confirmado) {
      return;
    }

    this.productosService
      .eliminar(producto.id)
      .subscribe({

        next: () => {

          this.productos.update(productos =>
            productos.filter(
              item => item.id !== producto.id
            )
          );

          this.mensaje.set(
            'Producto eliminado correctamente'
          );
        },

        error: (error) => {

          console.error(
            'Error eliminando producto',
            error
          );

          this.mensaje.set(
            'No fue posible eliminar el producto'
          );
        }

      });
  }


  cancelarEdicion(): void {
    this.limpiarFormulario();
    this.mensaje.set('');
  }


  private limpiarFormulario(): void {

    this.productoFormulario = {
      nombre: '',
      precio: 0,
      stock: 0
    };

    this.idEditando.set(null);
  }
}