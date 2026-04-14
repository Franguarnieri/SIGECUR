import { Inject, Injectable } from '@nestjs/common';
import { hashToken } from '../../../../shared/utils/hash.util';
import { FindUserByIdUseCase } from '../../../users/application/use-cases/find-user-by-id.use-case';
import { IRefreshTokenRepository } from '../../domain/repositories/refresh-token.repository.interface';
import { InvalidRefreshTokenException } from '../../domain/exceptions/auth.exceptions';
import { AccountInactiveException } from '../../domain/exceptions/auth.exceptions';
import { REFRESH_TOKEN_REPOSITORY } from '../../auth.constants';
import { TokensDto } from '../dtos/auth-tokens.dto';
import { LoginUseCase } from './login.use-case';

// ============================================================
// Caso de uso: Refresh Token con rotación.
// 1. Recibe el refresh token raw (UUID).
// 2. Busca su hash en DB.
// 3. Valida que no esté revocado ni expirado.
// 4. Revoca el token actual (rotación → single use).
// 5. Genera nuevo par de tokens.
// 6. Retorna los nuevos tokens.
// ============================================================

@Injectable()
export class RefreshTokenUseCase {
  constructor(
    @Inject(REFRESH_TOKEN_REPOSITORY)
    private readonly refreshTokenRepository: IRefreshTokenRepository,
    private readonly findUserByIdUseCase: FindUserByIdUseCase,
    private readonly loginUseCase: LoginUseCase,
  ) {}

  async execute(rawToken: string): Promise<TokensDto> {
    const tokenHash = hashToken(rawToken);
    const stored = await this.refreshTokenRepository.findByTokenHash(tokenHash);

    if (!stored || stored.isRevoked) {
      throw new InvalidRefreshTokenException();
    }

    if (stored.expiresAt < new Date()) {
      await this.refreshTokenRepository.revokeByTokenHash(tokenHash);
      throw new InvalidRefreshTokenException();
    }

    // Verificar que el usuario siga activo
    const user = await this.findUserByIdUseCase.execute(stored.userId);
    if (!user.isActive) {
      throw new AccountInactiveException();
    }

    // Revocar token usado (rotación)
    await this.refreshTokenRepository.revokeByTokenHash(tokenHash);

    // Emitir nuevos tokens
    return this.loginUseCase.generateTokens(stored.userId, user.email, []);
  }
}
