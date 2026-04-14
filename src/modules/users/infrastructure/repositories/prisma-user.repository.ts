import { Injectable } from '@nestjs/common';
import { Prisma } from '@prisma/client';
import { PrismaService } from '../../../../infrastructure/database/prisma.service';
import { User } from '../../domain/entities/user.entity';
import {
  CreateUserData,
  FindAllUsersParams,
  IUserRepository,
  UpdateUserData,
} from '../../domain/repositories/user.repository.interface';
import { UserMapper } from '../mappers/user.mapper';

// ============================================================
// Implementación concreta del repositorio usando Prisma.
// Solo esta capa conoce Prisma. El dominio no lo toca.
// ============================================================

@Injectable()
export class PrismaUserRepository implements IUserRepository {
  constructor(private readonly prisma: PrismaService) {}

  async create(data: CreateUserData): Promise<User> {
    const record = await this.prisma.user.create({
      data: {
        email: data.email,
        password: data.password,
        firstName: data.firstName,
        lastName: data.lastName,
        isActive: data.isActive ?? true,
        tenantId: data.tenantId ?? null,
      },
    });
    return UserMapper.toDomain(record);
  }

  async findById(id: string): Promise<User | null> {
    const record = await this.prisma.user.findFirst({
      where: { id, deletedAt: null },
    });
    return record ? UserMapper.toDomain(record) : null;
  }

  async findByEmail(email: string): Promise<User | null> {
    const record = await this.prisma.user.findFirst({
      where: { email, deletedAt: null },
    });
    return record ? UserMapper.toDomain(record) : null;
  }

  async findAll(params: FindAllUsersParams): Promise<{ users: User[]; total: number }> {
    const { page, limit, sortBy, sortOrder, search, isActive, tenantId } = params;

    const where: Prisma.UserWhereInput = {
      deletedAt: null,
      ...(isActive !== undefined && { isActive }),
      ...(tenantId && { tenantId }),
      ...(search && {
        OR: [
          { firstName: { contains: search, mode: 'insensitive' } },
          { lastName: { contains: search, mode: 'insensitive' } },
          { email: { contains: search, mode: 'insensitive' } },
        ],
      }),
    };

    const allowedSortFields = ['createdAt', 'updatedAt', 'email', 'firstName', 'lastName'];
    const orderBy = allowedSortFields.includes(sortBy)
      ? { [sortBy]: sortOrder }
      : { createdAt: sortOrder as Prisma.SortOrder };

    const [records, total] = await this.prisma.$transaction([
      this.prisma.user.findMany({
        where,
        orderBy,
        skip: (page - 1) * limit,
        take: limit,
      }),
      this.prisma.user.count({ where }),
    ]);

    return { users: records.map(UserMapper.toDomain), total };
  }

  async update(id: string, data: UpdateUserData): Promise<User> {
    const record = await this.prisma.user.update({
      where: { id },
      data: {
        ...(data.firstName !== undefined && { firstName: data.firstName }),
        ...(data.lastName !== undefined && { lastName: data.lastName }),
        ...(data.isActive !== undefined && { isActive: data.isActive }),
        ...(data.password !== undefined && { password: data.password }),
      },
    });
    return UserMapper.toDomain(record);
  }

  async softDelete(id: string): Promise<void> {
    await this.prisma.user.update({
      where: { id },
      data: { deletedAt: new Date() },
    });
  }

  async existsByEmail(email: string): Promise<boolean> {
    const count = await this.prisma.user.count({
      where: { email, deletedAt: null },
    });
    return count > 0;
  }
}
