import { Injectable } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { hashPassword } from '../../../../shared/utils/hash.util';
import { FindUserByEmailUseCase } from '../../../users/application/use-cases/find-user-by-email.use-case';
import { UserAlreadyExistsException } from '../../../users/domain/exceptions/user.exceptions';
import { IUserRepository } from '../../../users/domain/repositories/user.repository.interface';
import { Inject } from '@nestjs/common';
import { USER_REPOSITORY } from '../../../users/users.constants';
import { UserMapper } from '../../../users/infrastructure/mappers/user.mapper';
import { AuthResponseDto } from '../dtos/auth-tokens.dto';
import { RegisterDto } from '../dtos/register.dto';
import { LoginUseCase } from './login.use-case';

// ============================================================
// Caso de uso: Register.
// Crea un usuario nuevo y devuelve tokens inmediatamente
// (no requiere un segundo paso de login).
// ============================================================

@Injectable()
export class RegisterUseCase {
  constructor(
    @Inject(USER_REPOSITORY)
    private readonly userRepository: IUserRepository,
    private readonly findUserByEmailUseCase: FindUserByEmailUseCase,
    private readonly loginUseCase: LoginUseCase,
    private readonly configService: ConfigService,
  ) {}

  async execute(dto: RegisterDto): Promise<AuthResponseDto> {
    const existing = await this.findUserByEmailUseCase.execute(dto.email);
    if (existing) {
      throw new UserAlreadyExistsException(dto.email);
    }

    const saltRounds = this.configService.get<number>('security.bcryptSaltRounds', 12);
    const hashedPassword = await hashPassword(dto.password, saltRounds);

    const user = await this.userRepository.create({
      email: dto.email.toLowerCase().trim(),
      password: hashedPassword,
      firstName: dto.firstName.trim(),
      lastName: dto.lastName.trim(),
      isActive: true,
    });

    const tokens = await this.loginUseCase.generateTokens(user.id, user.email, []);

    return {
      user: UserMapper.toResponseDto(user),
      tokens,
    };
  }
}
