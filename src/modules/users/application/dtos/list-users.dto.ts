import { ApiPropertyOptional } from '@nestjs/swagger';
import { Transform } from 'class-transformer';
import { IsBoolean, IsOptional, IsString, MaxLength } from 'class-validator';
import { BaseQueryDto } from '../../../../shared/dtos/pagination.dto';

// ============================================================
// DTO para listar usuarios con filtros, búsqueda y paginación.
// Extiende BaseQueryDto para heredar page, limit, sortBy, sortOrder.
// ============================================================

export class ListUsersDto extends BaseQueryDto {
  @ApiPropertyOptional({
    description: 'Búsqueda por nombre, apellido o email (parcial, case-insensitive)',
    example: 'juan',
  })
  @IsOptional()
  @IsString()
  @MaxLength(100)
  search?: string;

  @ApiPropertyOptional({
    description: 'Filtrar por estado activo',
    example: true,
  })
  @IsOptional()
  @Transform(({ value }) => {
    if (value === 'true') return true;
    if (value === 'false') return false;
    return value;
  })
  @IsBoolean()
  isActive?: boolean;
}
