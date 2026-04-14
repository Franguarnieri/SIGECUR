import { createParamDecorator, ExecutionContext } from '@nestjs/common';
import { AuthenticatedUser } from '../types/api-response.types';

// ============================================================
// Extrae el usuario autenticado del request.
//
// Uso:
//   @CurrentUser() user: AuthenticatedUser
//   @CurrentUser('userId') userId: string
// ============================================================

export const CurrentUser = createParamDecorator(
  (
    data: keyof AuthenticatedUser | undefined,
    ctx: ExecutionContext,
  ): AuthenticatedUser | string | string[] | undefined => {
    const request = ctx.switchToHttp().getRequest<{ user: AuthenticatedUser }>();
    const user = request.user;
    return data ? user?.[data] : user;
  },
);
