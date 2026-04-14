import {
  ArgumentsHost,
  Catch,
  ExceptionFilter,
  HttpException,
  HttpStatus,
  Logger,
} from '@nestjs/common';
import { Prisma } from '@prisma/client';
import { Request, Response } from 'express';
import { ApiErrorResponse } from '../types/api-response.types';

// ============================================================
// Filtro global de excepciones.
// Centraliza el manejo de todos los errores:
//   - HttpException (y sus subclases, incluidas las de dominio)
//   - Errores de Prisma (P2002 unique, P2025 not found, etc.)
//   - Errores desconocidos → 500 genérico
// ============================================================

@Catch()
export class AllExceptionsFilter implements ExceptionFilter {
  private readonly logger = new Logger(AllExceptionsFilter.name);

  catch(exception: unknown, host: ArgumentsHost): void {
    const ctx = host.switchToHttp();
    const response = ctx.getResponse<Response>();
    const request = ctx.getRequest<Request>();

    const { status, errorResponse } = this.buildErrorResponse(exception, request);

    const isServerError = status >= 500;
    if (isServerError) {
      this.logger.error(
        `[${request.method}] ${request.url} → ${status}`,
        exception instanceof Error ? exception.stack : JSON.stringify(exception),
      );
    } else {
      this.logger.warn(`[${request.method}] ${request.url} → ${status}: ${errorResponse.message}`);
    }

    response.status(status).json(errorResponse);
  }

  private buildErrorResponse(
    exception: unknown,
    request: Request,
  ): { status: number; errorResponse: ApiErrorResponse } {
    const timestamp = new Date().toISOString();
    const path = request.url;

    // ── HttpException ──────────────────────────────────────
    if (exception instanceof HttpException) {
      const status = exception.getStatus();
      const exceptionResponse = exception.getResponse();

      let message: string = exception.message;
      let details: unknown;
      let errorCode: string = this.statusToErrorCode(status);

      if (typeof exceptionResponse === 'object' && exceptionResponse !== null) {
        const resp = exceptionResponse as Record<string, unknown>;

        // class-validator errors: message es array de strings
        if (Array.isArray(resp.message)) {
          message = 'Validation failed';
          details = resp.message;
          errorCode = 'VALIDATION_ERROR';
        } else if (typeof resp.message === 'string') {
          message = resp.message;
        }

        if (typeof resp.errorCode === 'string') {
          errorCode = resp.errorCode;
        }
      }

      return { status, errorResponse: { success: false, message, errorCode, details, timestamp, path } };
    }

    // ── Prisma Errors ──────────────────────────────────────
    if (exception instanceof Prisma.PrismaClientKnownRequestError) {
      return this.handlePrismaError(exception, timestamp, path);
    }

    if (exception instanceof Prisma.PrismaClientValidationError) {
      return {
        status: HttpStatus.BAD_REQUEST,
        errorResponse: {
          success: false,
          message: 'Invalid data provided to the database',
          errorCode: 'DATABASE_VALIDATION_ERROR',
          timestamp,
          path,
        },
      };
    }

    // ── Unknown Error ──────────────────────────────────────
    return {
      status: HttpStatus.INTERNAL_SERVER_ERROR,
      errorResponse: {
        success: false,
        message: 'An unexpected error occurred',
        errorCode: 'INTERNAL_SERVER_ERROR',
        timestamp,
        path,
      },
    };
  }

  private handlePrismaError(
    error: Prisma.PrismaClientKnownRequestError,
    timestamp: string,
    path: string,
  ): { status: number; errorResponse: ApiErrorResponse } {
    switch (error.code) {
      case 'P2002': // Unique constraint violation
        return {
          status: HttpStatus.CONFLICT,
          errorResponse: {
            success: false,
            message: 'A record with this data already exists',
            errorCode: 'UNIQUE_CONSTRAINT_VIOLATION',
            details: { fields: error.meta?.target },
            timestamp,
            path,
          },
        };

      case 'P2025': // Record not found
        return {
          status: HttpStatus.NOT_FOUND,
          errorResponse: {
            success: false,
            message: 'Record not found',
            errorCode: 'RECORD_NOT_FOUND',
            timestamp,
            path,
          },
        };

      case 'P2003': // Foreign key constraint
        return {
          status: HttpStatus.BAD_REQUEST,
          errorResponse: {
            success: false,
            message: 'Referenced record does not exist',
            errorCode: 'FOREIGN_KEY_CONSTRAINT',
            timestamp,
            path,
          },
        };

      default:
        this.logger.error(`Unhandled Prisma error: ${error.code}`, error.message);
        return {
          status: HttpStatus.INTERNAL_SERVER_ERROR,
          errorResponse: {
            success: false,
            message: 'Database operation failed',
            errorCode: 'DATABASE_ERROR',
            timestamp,
            path,
          },
        };
    }
  }

  private statusToErrorCode(status: number): string {
    const map: Record<number, string> = {
      400: 'BAD_REQUEST',
      401: 'UNAUTHORIZED',
      403: 'FORBIDDEN',
      404: 'NOT_FOUND',
      409: 'CONFLICT',
      422: 'UNPROCESSABLE_ENTITY',
      429: 'TOO_MANY_REQUESTS',
      500: 'INTERNAL_SERVER_ERROR',
    };
    return map[status] ?? 'UNKNOWN_ERROR';
  }
}
