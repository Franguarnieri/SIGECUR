import { ApiProperty, ApiPropertyOptional } from '@nestjs/swagger';
import {
  IsBoolean,
  IsEmail,
  IsOptional,
  IsString,
  IsUUID,
  Matches,
  MaxLength,
  MinLength,
} from 'class-validator';

// ============================================================
// DTO para creación de usuario.
// Las validaciones se ejecutan en el ValidationPipe global.
// ============================================================

export class CreateUserDto {
  @ApiProperty({
    example: 'juan.perez@empresa.com',
    description: 'Email único del usuario',
  })
  @IsEmail({}, { message: 'email must be a valid email address' })
  email: string;

  @ApiProperty({
    example: 'Secure1234!',
    description: 'Contraseña: mínimo 8 caracteres, al menos una mayúscula, una minúscula, un número',
  })
  @IsString()
  @MinLength(8, { message: 'password must be at least 8 characters' })
  @MaxLength(64, { message: 'password must not exceed 64 characters' })
  @Matches(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/, {
    message: 'password must contain at least one uppercase letter, one lowercase letter, and one number',
  })
  password: string;

  @ApiProperty({ example: 'Juan', description: 'Nombre del usuario' })
  @IsString()
  @MinLength(2)
  @MaxLength(50)
  firstName: string;

  @ApiProperty({ example: 'Pérez', description: 'Apellido del usuario' })
  @IsString()
  @MinLength(2)
  @MaxLength(50)
  lastName: string;

  @ApiPropertyOptional({
    description: 'Estado activo del usuario (default: true)',
    default: true,
  })
  @IsOptional()
  @IsBoolean()
  isActive?: boolean = true;

  @ApiPropertyOptional({
    description: 'ID del tenant (para multi-tenancy)',
    example: 'uuid-del-tenant',
  })
  @IsOptional()
  @IsUUID()
  tenantId?: string;
}
