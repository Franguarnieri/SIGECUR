import { User as PrismaUser } from '@prisma/client';
import { User } from '../../domain/entities/user.entity';
import { UserResponseDto } from '../../application/dtos/user-response.dto';

// ============================================================
// Mapper entre el modelo Prisma (infraestructura) y
// la entidad de dominio (domain).
// ============================================================

export class UserMapper {
  static toDomain(record: PrismaUser): User {
    return new User({
      id: record.id,
      email: record.email,
      password: record.password,
      firstName: record.firstName,
      lastName: record.lastName,
      isActive: record.isActive,
      tenantId: record.tenantId,
      createdAt: record.createdAt,
      updatedAt: record.updatedAt,
      deletedAt: record.deletedAt,
    });
  }

  static toResponseDto(user: User): UserResponseDto {
    return {
      id: user.id,
      email: user.email,
      firstName: user.firstName,
      lastName: user.lastName,
      fullName: user.fullName,
      isActive: user.isActive,
      tenantId: user.tenantId ?? null,
      createdAt: user.createdAt,
      updatedAt: user.updatedAt,
    };
  }
}
