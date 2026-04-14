import { Inject, Injectable } from '@nestjs/common';
import { IUserRepository } from '../../domain/repositories/user.repository.interface';
import { UserNotFoundException } from '../../domain/exceptions/user.exceptions';
import { USER_REPOSITORY } from '../../users.constants';
import { UserMapper } from '../../infrastructure/mappers/user.mapper';
import { UserResponseDto } from '../dtos/user-response.dto';

@Injectable()
export class FindUserByIdUseCase {
  constructor(
    @Inject(USER_REPOSITORY)
    private readonly userRepository: IUserRepository,
  ) {}

  async execute(id: string): Promise<UserResponseDto> {
    const user = await this.userRepository.findById(id);

    if (!user || user.isDeleted()) {
      throw new UserNotFoundException(id);
    }

    return UserMapper.toResponseDto(user);
  }
}
