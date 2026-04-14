import { SetMetadata } from '@nestjs/common';

// ============================================================
// Marca un endpoint como público (no requiere JWT).
// El JwtAuthGuard revisa esta metadata antes de validar.
// ============================================================

export const IS_PUBLIC_KEY = 'isPublic';
export const Public = () => SetMetadata(IS_PUBLIC_KEY, true);
