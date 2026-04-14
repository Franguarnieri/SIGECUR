import { ConflictException, NotFoundException } from '@nestjs/common';

// ============================================================
// Excepciones de dominio del módulo Users.
// Extienden HttpException para que el filtro global las capture
// y devuelva el status HTTP correcto con el errorCode adecuado.
// ============================================================

export class UserNotFoundException extends NotFoundException {
  constructor(identifier: string) {
    super({
      message: `User not found: ${identifier}`,
      errorCode: 'USER_NOT_FOUND',
    });
  }
}

export class UserAlreadyExistsException extends ConflictException {
  constructor(email: string) {
    super({
      message: `User with email '${email}' already exists`,
      errorCode: 'USER_ALREADY_EXISTS',
    });
  }
}

export class UserInactiveException extends NotFoundException {
  constructor() {
    super({
      message: 'User account is inactive or has been deleted',
      errorCode: 'USER_INACTIVE',
    });
  }
}
