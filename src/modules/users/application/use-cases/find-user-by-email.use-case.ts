import { Inject, Injectable } from '@nestjs/common';
import { User } from '../../domain/entities/user.entity';
import { IUserRepository } from '../../domain/repositories/user.repository.interface';
import { USER_REPOSITORY } from '../../users.constants';

// ============================================================
// Este caso de uso devuelve la entidad de dominio completa
// (incluyendo password hash) porque es consumido por AuthModule
// para validación de credenciales.
// NO exponer via controller directamente.
// ============================================================

@Injectable()
export class FindUserByEmailUseCase {
  constructor(
    @Inject(USER_REPOSITORY)
    private readonly userRepository: IUserRepository,
  ) {}

  async execute(email: string): Promise<User | null> {
    return this.userRepository.findByEmail(email.toLowerCase().trim());
  }
}
