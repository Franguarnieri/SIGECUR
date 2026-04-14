// ============================================================
// Tipos de respuesta estándar de la API.
// Todos los endpoints devuelven este formato.
// ============================================================

export interface PaginationMeta {
  total: number;
  page: number;
  limit: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPrevPage: boolean;
}

export interface ApiResponse<T = unknown> {
  success: boolean;
  message: string;
  data?: T;
  meta?: PaginationMeta;
}

export interface ApiErrorResponse {
  success: false;
  message: string;
  errorCode: string;
  details?: unknown;
  timestamp: string;
  path: string;
}

// Tipo de usuario autenticado que se adjunta a request.user
export interface AuthenticatedUser {
  userId: string;
  email: string;
  roles: string[];
  tenantId?: string;
}

// Payload del JWT
export interface JwtPayload {
  sub: string;
  email: string;
  roles: string[];
  tenantId?: string;
}
