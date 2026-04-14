import { UnauthorizedException } from '@nestjs/common';

// ============================================================
// Excepciones de dominio del módulo Auth.
// ============================================================

export class InvalidCredentialsException extends UnauthorizedException {
  constructor() {
    super({
      message: 'Invalid email or password',
      errorCode: 'INVALID_CREDENTIALS',
    });
  }
}

export class InvalidRefreshTokenException extends UnauthorizedException {
  constructor() {
    super({
      message: 'Refresh token is invalid, expired, or has been revoked',
      errorCode: 'INVALID_REFRESH_TOKEN',
    });
  }
}

export class AccountInactiveException extends UnauthorizedException {
  constructor() {
    super({
      message: 'This account is inactive. Please contact support.',
      errorCode: 'ACCOUNT_INACTIVE',
    });
  }
}
