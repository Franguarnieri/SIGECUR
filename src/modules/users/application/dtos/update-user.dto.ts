import { ApiPropertyOptional } from '@nestjs/swagger';
import { IsBoolean, IsOptional, IsString, MaxLength, MinLength } from 'class-validator';

// ============================================================
// DTO para actualización parcial de usuario.
// Todos los campos son opcionales (PATCH semántico).
// No se permite cambiar email ni password desde este endpoint.
// El cambio de password tiene su propio endpoint dedicado.
// ============================================================

export class UpdateUserDto {
  @ApiPropertyOptional({ example: 'Juan Actualizado' })
  @IsOptional()
  @IsString()
  @MinLength(2)
  @MaxLength(50)
  firstName?: string;

  @ApiPropertyOptional({ example: 'Pérez Nuevo' })
  @IsOptional()
  @IsString()
  @MinLength(2)
  @MaxLength(50)
  lastName?: string;

  @ApiPropertyOptional({ description: 'Activar o desactivar el usuario' })
  @IsOptional()
  @IsBoolean()
  isActive?: boolean;
}
