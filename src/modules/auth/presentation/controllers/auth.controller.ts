import {
  Body,
  Controller,
  Get,
  HttpCode,
  HttpStatus,
  Post,
  UseGuards,
} from '@nestjs/common';
import {
  ApiBearerAuth,
  ApiOperation,
  ApiResponse,
  ApiTags,
} from '@nestjs/swagger';
import { Public } from '../../../../shared/decorators/public.decorator';
import { CurrentUser } from '../../../../shared/decorators/current-user.decorator';
import { JwtAuthGuard } from '../../../../shared/guards/jwt-auth.guard';
import { AuthenticatedUser, ApiResponse as ApiResponseType } from '../../../../shared/types/api-response.types';
import { AuthResponseDto, TokensDto } from '../../application/dtos/auth-tokens.dto';
import { LoginDto } from '../../application/dtos/login.dto';
import { RefreshTokenDto } from '../../application/dtos/refresh-token.dto';
import { RegisterDto } from '../../application/dtos/register.dto';
import { GetMeUseCase } from '../../application/use-cases/get-me.use-case';
import { LoginUseCase } from '../../application/use-cases/login.use-case';
import { LogoutUseCase } from '../../application/use-cases/logout.use-case';
import { RefreshTokenUseCase } from '../../application/use-cases/refresh-token.use-case';
import { RegisterUseCase } from '../../application/use-cases/register.use-case';
import { UserResponseDto } from '../../../users/application/dtos/user-response.dto';

// ============================================================
// Controlador de autenticación.
// Endpoints públicos: /login, /register, /refresh
// Endpoints protegidos: /me, /logout
// ============================================================

@ApiTags('auth')
@Controller('auth')
export class AuthController {
  constructor(
    private readonly loginUseCase: LoginUseCase,
    private readonly registerUseCase: RegisterUseCase,
    private readonly refreshTokenUseCase: RefreshTokenUseCase,
    private readonly logoutUseCase: LogoutUseCase,
    private readonly getMeUseCase: GetMeUseCase,
  ) {}

  // ── POST /auth/register ──────────────────────────────────
  @Post('register')
  @Public()
  @HttpCode(HttpStatus.CREATED)
  @ApiOperation({ summary: 'Registrar nuevo usuario' })
  @ApiResponse({ status: 201, description: 'Registro exitoso, retorna usuario y tokens' })
  @ApiResponse({ status: 409, description: 'El email ya está registrado' })
  async register(
    @Body() dto: RegisterDto,
  ): Promise<ApiResponseType<AuthResponseDto>> {
    const data = await this.registerUseCase.execute(dto);
    return { success: true, message: 'Registration successful', data };
  }

  // ── POST /auth/login ─────────────────────────────────────
  @Post('login')
  @Public()
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: 'Iniciar sesión' })
  @ApiResponse({ status: 200, description: 'Login exitoso, retorna usuario y tokens' })
  @ApiResponse({ status: 401, description: 'Credenciales inválidas' })
  async login(
    @Body() dto: LoginDto,
  ): Promise<ApiResponseType<AuthResponseDto>> {
    const data = await this.loginUseCase.execute(dto);
    return { success: true, message: 'Login successful', data };
  }

  // ── POST /auth/refresh ───────────────────────────────────
  @Post('refresh')
  @Public()
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: 'Renovar access token usando refresh token' })
  @ApiResponse({ status: 200, description: 'Tokens renovados exitosamente' })
  @ApiResponse({ status: 401, description: 'Refresh token inválido o expirado' })
  async refresh(
    @Body() dto: RefreshTokenDto,
  ): Promise<ApiResponseType<TokensDto>> {
    const data = await this.refreshTokenUseCase.execute(dto.refreshToken);
    return { success: true, message: 'Token refreshed successfully', data };
  }

  // ── POST /auth/logout ────────────────────────────────────
  @Post('logout')
  @UseGuards(JwtAuthGuard)
  @ApiBearerAuth()
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: 'Cerrar sesión (revoca el refresh token)' })
  @ApiResponse({ status: 200, description: 'Sesión cerrada exitosamente' })
  async logout(
    @Body() dto: RefreshTokenDto,
  ): Promise<ApiResponseType<null>> {
    await this.logoutUseCase.execute(dto.refreshToken);
    return { success: true, message: 'Logged out successfully', data: null };
  }

  // ── POST /auth/logout-all ────────────────────────────────
  @Post('logout-all')
  @UseGuards(JwtAuthGuard)
  @ApiBearerAuth()
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: 'Cerrar todas las sesiones activas del usuario' })
  @ApiResponse({ status: 200, description: 'Todas las sesiones cerradas' })
  async logoutAll(
    @CurrentUser() user: AuthenticatedUser,
  ): Promise<ApiResponseType<null>> {
    await this.logoutUseCase.executeGlobal(user.userId);
    return { success: true, message: 'All sessions terminated successfully', data: null };
  }

  // ── GET /auth/me ─────────────────────────────────────────
  @Get('me')
  @UseGuards(JwtAuthGuard)
  @ApiBearerAuth()
  @ApiOperation({ summary: 'Obtener perfil del usuario autenticado' })
  @ApiResponse({ status: 200, description: 'Perfil del usuario' })
  @ApiResponse({ status: 401, description: 'No autenticado' })
  async getMe(
    @CurrentUser() user: AuthenticatedUser,
  ): Promise<ApiResponseType<UserResponseDto>> {
    const data = await this.getMeUseCase.execute(user.userId);
    return { success: true, message: 'Profile retrieved successfully', data };
  }
}
