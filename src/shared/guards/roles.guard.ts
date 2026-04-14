import { CanActivate, ExecutionContext, ForbiddenException, Injectable } from '@nestjs/common';
import { Reflector } from '@nestjs/core';
import { ROLES_KEY } from '../decorators/roles.decorator';
import { AuthenticatedUser } from '../types/api-response.types';

// ============================================================
// Guard de roles.
// Verifica que el usuario autenticado tenga al menos uno
// de los roles requeridos por el endpoint (@Roles(...)).
// Si no hay roles requeridos, el acceso es libre (post-auth).
// ============================================================

@Injectable()
export class RolesGuard implements CanActivate {
  constructor(private readonly reflector: Reflector) {}

  canActivate(context: ExecutionContext): boolean {
    const requiredRoles = this.reflector.getAllAndOverride<string[]>(ROLES_KEY, [
      context.getHandler(),
      context.getClass(),
    ]);

    // Sin restricción de roles definida → acceso permitido
    if (!requiredRoles || requiredRoles.length === 0) return true;

    const request = context.switchToHttp().getRequest<{ user: AuthenticatedUser }>();
    const user = request.user;

    if (!user?.roles?.length) {
      throw new ForbiddenException('You do not have permission to access this resource');
    }

    const hasRole = requiredRoles.some((role) => user.roles.includes(role));

    if (!hasRole) {
      throw new ForbiddenException('Insufficient permissions for this resource');
    }

    return true;
  }
}
