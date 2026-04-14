import { PaginationMeta } from '../types/api-response.types';

// ============================================================
// Construye el objeto meta de paginación estándar.
// ============================================================

export function buildPaginationMeta(
  total: number,
  page: number,
  limit: number,
): PaginationMeta {
  const totalPages = Math.ceil(total / limit);
  return {
    total,
    page,
    limit,
    totalPages,
    hasNextPage: page < totalPages,
    hasPrevPage: page > 1,
  };
}
