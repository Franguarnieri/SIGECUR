import { Inject, Injectable } from '@nestjs/common';
import { hashToken } from '../../../../shared/utils/hash.util';
import { IRefreshTokenRepository } from '../../domain/repositories/refresh-token.repository.interface';
import { REFRESH_TOKEN_REPOSITORY } from '../../auth.constants';

// ============================================================
// Caso de uso: Logout.
// Revoca el refresh token específico entregado.
// El access token expira solo (no hay blacklist de JWTs).
// Opcional: revocar TODOS los tokens del usuario (logout global).
// ============================================================

@Injectable()
export class LogoutUseCase {
  constructor(
    @Inject(REFRESH_TOKEN_REPOSITORY)
    private readonly refreshTokenRepository: IRefreshTokenRepository,
  ) {}

  async execute(rawToken: string): Promise<void> {
    const tokenHash = hashToken(rawToken);
    await this.refreshTokenRepository.revokeByTokenHash(tokenHash);
  }

  async executeGlobal(userId: string): Promise<void> {
    await this.refreshTokenRepository.revokeAllByUserId(userId);
  }
}
