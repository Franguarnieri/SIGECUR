import { Inject, Injectable } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { JwtService } from '@nestjs/jwt';
import { v4 as uuidv4 } from 'uuid';
import { comparePasswords, hashToken } from '../../../../shared/utils/hash.util';
import { JwtPayload } from '../../../../shared/types/api-response.types';
import { FindUserByEmailUseCase } from '../../../users/application/use-cases/find-user-by-email.use-case';
import { UserMapper } from '../../../users/infrastructure/mappers/user.mapper';
import { AccountInactiveException, InvalidCredentialsException } from '../../domain/exceptions/auth.exceptions';
import { IRefreshTokenRepository } from '../../domain/repositories/refresh-token.repository.interface';
import { REFRESH_TOKEN_REPOSITORY } from '../../auth.constants';
import { AuthResponseDto } from '../dtos/auth-tokens.dto';
import { LoginDto } from '../dtos/login.dto';

// ============================================================
// Caso de uso: Login.
// 1. Busca el usuario por email.
// 2. Verifica la contraseña.
// 3. Verifica que la cuenta esté activa.
// 4. Genera access token (JWT) y refresh token (UUID opaco).
// 5. Almacena el hash del refresh token en DB.
// 6. Retorna tokens + datos del usuario.
// ============================================================

@Injectable()
export class LoginUseCase {
  constructor(
    private readonly findUserByEmailUseCase: FindUserByEmailUseCase,
    @Inject(REFRESH_TOKEN_REPOSITORY)
    private readonly refreshTokenRepository: IRefreshTokenRepository,
    private readonly jwtService: JwtService,
    private readonly configService: ConfigService,
  ) {}

  async execute(dto: LoginDto): Promise<AuthResponseDto> {
    const user = await this.findUserByEmailUseCase.execute(dto.email);

    if (!user) {
      throw new InvalidCredentialsException();
    }

    const passwordValid = await comparePasswords(dto.password, user.password);
    if (!passwordValid) {
      throw new InvalidCredentialsException();
    }

    if (!user.isEnabled()) {
      throw new AccountInactiveException();
    }

    const tokens = await this.generateTokens(user.id, user.email, []);

    return {
      user: UserMapper.toResponseDto(user),
      tokens,
    };
  }

  async generateTokens(
    userId: string,
    email: string,
    roles: string[],
    tenantId?: string,
  ) {
    const payload: JwtPayload = { sub: userId, email, roles, tenantId };

    const accessToken = this.jwtService.sign(payload, {
      secret: this.configService.get<string>('jwt.accessSecret'),
      expiresIn: this.configService.get<string>('jwt.accessExpiration'),
    });

    const refreshTokenRaw = uuidv4();
    const tokenHash = hashToken(refreshTokenRaw);

    const refreshExpiration = this.configService.get<string>('jwt.refreshExpiration', '7d');
    const expiresAt = this.parseExpiration(refreshExpiration);

    await this.refreshTokenRepository.create({ tokenHash, userId, expiresAt });

    const accessExpSeconds = this.expirationToSeconds(
      this.configService.get<string>('jwt.accessExpiration', '15m'),
    );

    return {
      accessToken,
      refreshToken: refreshTokenRaw,
      tokenType: 'Bearer',
      expiresIn: accessExpSeconds,
    };
  }

  private parseExpiration(expiration: string): Date {
    const now = new Date();
    const value = parseInt(expiration.slice(0, -1), 10);
    const unit = expiration.slice(-1);

    switch (unit) {
      case 's': return new Date(now.getTime() + value * 1000);
      case 'm': return new Date(now.getTime() + value * 60 * 1000);
      case 'h': return new Date(now.getTime() + value * 60 * 60 * 1000);
      case 'd': return new Date(now.getTime() + value * 24 * 60 * 60 * 1000);
      default:  return new Date(now.getTime() + 7 * 24 * 60 * 60 * 1000);
    }
  }

  private expirationToSeconds(expiration: string): number {
    const value = parseInt(expiration.slice(0, -1), 10);
    const unit = expiration.slice(-1);
    switch (unit) {
      case 's': return value;
      case 'm': return value * 60;
      case 'h': return value * 60 * 60;
      case 'd': return value * 24 * 60 * 60;
      default:  return 900;
    }
  }
}
