import { ApiProperty } from '@nestjs/swagger';
import { UserResponseDto } from '../../../users/application/dtos/user-response.dto';

// ============================================================
// DTOs de respuesta de autenticación.
// ============================================================

export class TokensDto {
  @ApiProperty({ example: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' })
  accessToken: string;

  @ApiProperty({ example: 'a1b2c3d4-e5f6-...' })
  refreshToken: string;

  @ApiProperty({ example: 'Bearer' })
  tokenType: string;

  @ApiProperty({ example: 900, description: 'Expiración del access token en segundos' })
  expiresIn: number;
}

export class AuthResponseDto {
  @ApiProperty({ type: () => UserResponseDto })
  user: UserResponseDto;

  @ApiProperty({ type: () => TokensDto })
  tokens: TokensDto;
}
