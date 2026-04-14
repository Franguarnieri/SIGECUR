import { Module } from '@nestjs/common';
import { ConfigModule } from '@nestjs/config';
import { APP_FILTER, APP_GUARD, APP_INTERCEPTOR } from '@nestjs/core';
import configuration from './config/configuration';
import { envValidationSchema } from './config/env.validation';
import { PrismaModule } from './infrastructure/database/prisma.module';
import { AllExceptionsFilter } from './shared/filters/all-exceptions.filter';
import { JwtAuthGuard } from './shared/guards/jwt-auth.guard';
import { RolesGuard } from './shared/guards/roles.guard';
import { LoggingInterceptor } from './shared/interceptors/logging.interceptor';
import { TransformResponseInterceptor } from './shared/interceptors/transform-response.interceptor';
import { AuthModule } from './modules/auth/auth.module';
import { HealthModule } from './modules/health/health.module';
import { UsersModule } from './modules/users/users.module';

// ============================================================
// AppModule: módulo raíz de la aplicación.
//
// Estrategia de guards globales:
//   - JwtAuthGuard: protege todas las rutas por defecto.
//     Las rutas públicas se marcan con @Public().
//   - RolesGuard: verifica roles cuando se usa @Roles().
//
// Orden importa: Logging → Response Transform.
// El ExceptionsFilter se registra antes de los interceptors.
// ============================================================

@Module({
  imports: [
    // Config global con validación de env vars al inicio
    ConfigModule.forRoot({
      isGlobal: true,
      load: [configuration],
      validationSchema: envValidationSchema,
      validationOptions: {
        allowUnknown: false,
        abortEarly: true,
      },
    }),

    // Base de datos (global: disponible en todos los módulos)
    PrismaModule,

    // Feature modules
    HealthModule,
    AuthModule,
    UsersModule,
  ],
  providers: [
    // Filtro global de excepciones
    {
      provide: APP_FILTER,
      useClass: AllExceptionsFilter,
    },

    // Guards globales (orden: JWT primero, luego Roles)
    {
      provide: APP_GUARD,
      useClass: JwtAuthGuard,
    },
    {
      provide: APP_GUARD,
      useClass: RolesGuard,
    },

    // Interceptors globales (orden: Logging primero, luego Transform)
    {
      provide: APP_INTERCEPTOR,
      useClass: LoggingInterceptor,
    },
    {
      provide: APP_INTERCEPTOR,
      useClass: TransformResponseInterceptor,
    },
  ],
})
export class AppModule {}
