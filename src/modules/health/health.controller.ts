import { Controller, Get } from '@nestjs/common';
import { ApiOperation, ApiTags } from '@nestjs/swagger';
import { HealthCheck, HealthCheckService } from '@nestjs/terminus';
import { Public } from '../../shared/decorators/public.decorator';
import { PrismaHealthIndicator } from './indicators/prisma-health.indicator';

// ============================================================
// Health check endpoint.
// Ruta pública: no requiere autenticación.
// Útil para load balancers, Kubernetes liveness/readiness probes.
// ============================================================

@ApiTags('health')
@Controller('health')
export class HealthController {
  constructor(
    private readonly health: HealthCheckService,
    private readonly prismaIndicator: PrismaHealthIndicator,
  ) {}

  @Get()
  @Public()
  @HealthCheck()
  @ApiOperation({
    summary: 'Verificar estado del sistema',
    description: 'Retorna el estado de salud de la API y sus dependencias',
  })
  check() {
    return this.health.check([
      () => this.prismaIndicator.isHealthy('database'),
    ]);
  }
}
