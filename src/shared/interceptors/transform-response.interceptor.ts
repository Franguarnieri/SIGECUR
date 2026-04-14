import { CallHandler, ExecutionContext, Injectable, NestInterceptor } from '@nestjs/common';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ApiResponse } from '../types/api-response.types';

// ============================================================
// Envuelve las respuestas exitosas en el formato estándar.
// Si el use-case ya devuelve un ApiResponse (tiene 'success'),
// se pasa tal cual sin re-envolver.
// ============================================================

@Injectable()
export class TransformResponseInterceptor<T>
  implements NestInterceptor<T, ApiResponse<T>>
{
  intercept(context: ExecutionContext, next: CallHandler): Observable<ApiResponse<T>> {
    return next.handle().pipe(
      map((data) => {
        // Si ya viene en formato ApiResponse, no re-envolver
        if (
          data !== null &&
          data !== undefined &&
          typeof data === 'object' &&
          'success' in data &&
          typeof (data as Record<string, unknown>).success === 'boolean'
        ) {
          return data as ApiResponse<T>;
        }

        return {
          success: true,
          message: 'Request processed successfully',
          data,
        };
      }),
    );
  }
}
