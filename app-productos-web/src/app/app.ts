import { Component, inject, OnInit } from '@angular/core';
import { Producto } from './models/producto';
import { ProductosService } from './services/productos.service';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  productos: Producto[] = [];

  private readonly productosService =
    inject(ProductosService);

  ngOnInit(): void {
    this.cargarProductos();
  }

  cargarProductos(): void {
    this.productosService
      .obtenerTodos()
      .subscribe({
        next: (productos) => {
          this.productos = productos;
        },
        error: (error) => {
          console.error(
            'Error obteniendo productos',
            error
          );
        }
      });
  }
}