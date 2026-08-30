import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Producto } from '../models/producto';
import { CrearProducto } from '../models/crear-producto';
import { ActualizarProducto } from '../models/actualizar-producto';

@Injectable({
  providedIn: 'root'
})
export class ProductosService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'https://localhost:7050/api/productos';

  obtenerTodos(): Observable<Producto[]> {
    return this.http.get<Producto[]>(this.apiUrl);
  }

  crear(producto: CrearProducto): Observable<Producto> {
    return this.http.post<Producto>(
      this.apiUrl,
      producto
    );
  }

  actualizar(
    id: number,
    producto: ActualizarProducto
  ): Observable<Producto> {

    return this.http.put<Producto>(
      `${this.apiUrl}/${id}`,
      producto
    );
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }


}
