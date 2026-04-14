import { Injectable } from '@nestjs/common';
import { FindUserByIdUseCase } from '../../../users/application/use-cases/find-user-by-id.use-case';
import { UserResponseDto } from '../../../users/application/dtos/user-response.dto';

// ============================================================
// Caso de uso: Get Me.
// Obtiene el perfil del usuario actualmente autenticado.
// ============================================================

@Injectable()
export class GetMeUseCase {
  constructor(
    private readonly findUserByIdUseCase: FindUserByIdUseCase,
  ) {}

  async execute(userId: string): Promise<UserResponseDto> {
    return this.findUserByIdUseCase.execute(userId);
  }
}
