import { Inject, Injectable } from '@nestjs/common';
import { buildPaginationMeta } from '../../../../shared/utils/pagination.util';
import { ApiResponse } from '../../../../shared/types/api-response.types';
import { IUserRepository } from '../../domain/repositories/user.repository.interface';
import { USER_REPOSITORY } from '../../users.constants';
import { UserMapper } from '../../infrastructure/mappers/user.mapper';
import { ListUsersDto } from '../dtos/list-users.dto';
import { UserResponseDto } from '../dtos/user-response.dto';

@Injectable()
export class FindAllUsersUseCase {
  constructor(
    @Inject(USER_REPOSITORY)
    private readonly userRepository: IUserRepository,
  ) {}

  async execute(dto: ListUsersDto): Promise<ApiResponse<UserResponseDto[]>> {
    const { users, total } = await this.userRepository.findAll({
      page: dto.page,
      limit: dto.limit,
      sortBy: dto.sortBy ?? 'createdAt',
      sortOrder: dto.sortOrder ?? 'desc',
      search: dto.search,
      isActive: dto.isActive,
    });

    const data = users.map(UserMapper.toResponseDto);
    const meta = buildPaginationMeta(total, dto.page, dto.limit);

    return {
      success: true,
      message: 'Users retrieved successfully',
      data,
      meta,
    };
  }
}
