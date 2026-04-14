import { ApiProperty, ApiPropertyOptional } from '@nestjs/swagger';

// ============================================================
// DTO de respuesta para un usuario.
// NUNCA expone el campo password ni datos sensibles internos.
// ============================================================

export class UserResponseDto {
  @ApiProperty({ example: 'uuid-del-usuario' })
  id: string;

  @ApiProperty({ example: 'juan.perez@empresa.com' })
  email: string;

  @ApiProperty({ example: 'Juan' })
  firstName: string;

  @ApiProperty({ example: 'Pérez' })
  lastName: string;

  @ApiProperty({ example: 'Juan Pérez', description: 'Nombre completo' })
  fullName: string;

  @ApiProperty({ example: true })
  isActive: boolean;

  @ApiPropertyOptional({ example: 'uuid-del-tenant', nullable: true })
  tenantId: string | null;

  @ApiProperty({ example: '2024-01-01T00:00:00.000Z' })
  createdAt: Date;

  @ApiProperty({ example: '2024-01-01T00:00:00.000Z' })
  updatedAt: Date;
}
