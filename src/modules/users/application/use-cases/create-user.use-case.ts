import { Inject, Injectable } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { hashPassword } from '../../../../shared/utils/hash.util';
import { UserAlreadyExistsException } from '../../domain/exceptions/user.exceptions';
import { IUserRepository } from '../../domain/repositories/user.repository.interface';
import { USER_REPOSITORY } from '../../users.constants';
import { CreateUserDto } from '../dtos/create-user.dto';
import { UserResponseDto } from '../dtos/user-response.dto';
import { UserMapper } from '../../infrastructure/mappers/user.mapper';

@Injectable()
export class CreateUserUseCase {
  constructor(
    @Inject(USER_REPOSITORY)
    private readonly userRepository: IUserRepository,
    private readonly configService: ConfigService,
  ) {}

  async execute(dto: CreateUserDto): Promise<UserResponseDto> {
    const emailExists = await this.userRepository.existsByEmail(dto.email);
    if (emailExists) {
      throw new UserAlreadyExistsException(dto.email);
    }

    const saltRounds = this.configService.get<number>('security.bcryptSaltRounds', 12);
    const hashedPassword = await hashPassword(dto.password, saltRounds);

    const user = await this.userRepository.create({
      email: dto.email.toLowerCase().trim(),
      password: hashedPassword,
      firstName: dto.firstName.trim(),
      lastName: dto.lastName.trim(),
      isActive: dto.isActive ?? true,
      tenantId: dto.tenantId,
    });

    return UserMapper.toResponseDto(user);
  }
}
