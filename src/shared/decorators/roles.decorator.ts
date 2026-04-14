import { SetMetadata } from '@nestjs/common';

// ============================================================
// Especifica qué roles tienen acceso al endpoint.
// El RolesGuard lee esta metadata para hacer la verificación.
// ============================================================

export const ROLES_KEY = 'roles';
export const Roles = (...roles: string[]) => SetMetadata(ROLES_KEY, roles);
