import { Inject, Injectable } from '@nestjs/common';
import { IUserRepository } from '../../domain/repositories/user.repository.interface';
import { UserNotFoundException } from '../../domain/exceptions/user.exceptions';
import { USER_REPOSITORY } from '../../users.constants';
import { UserMapper } from '../../infrastructure/mappers/user.mapper';
import { UpdateUserDto } from '../dtos/update-user.dto';
import { UserResponseDto } from '../dtos/user-response.dto';

@Injectable()
export class UpdateUserUseCase {
  constructor(
    @Inject(USER_REPOSITORY)
    private readonly userRepository: IUserRepository,
  ) {}

  async execute(id: string, dto: UpdateUserDto): Promise<UserResponseDto> {
    const existing = await this.userRepository.findById(id);

    if (!existing || existing.isDeleted()) {
      throw new UserNotFoundException(id);
    }

    const updated = await this.userRepository.update(id, {
      firstName: dto.firstName?.trim(),
      lastName: dto.lastName?.trim(),
      isActive: dto.isActive,
    });

    return UserMapper.toResponseDto(updated);
  }
}
