import { ValidationPipe, Logger, VersioningType } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { NestFactory } from '@nestjs/core';
import { DocumentBuilder, SwaggerModule } from '@nestjs/swagger';
import { AppModule } from './app.module';

// ============================================================
// Bootstrap de la aplicación.
//
// Configuración en orden:
//   1. Global prefix + versioning
//   2. CORS
//   3. ValidationPipe global (class-validator)
//   4. Swagger (solo en non-production o si SWAGGER_ENABLED=true)
// ============================================================

async function bootstrap(): Promise<void> {
  const app = await NestFactory.create(AppModule, {
    logger: ['error', 'warn', 'log'],
  });

  const configService = app.get(ConfigService);
  const port = configService.get<number>('app.port', 3000);
  const apiPrefix = configService.get<string>('app.apiPrefix', 'api');
  const apiVersion = configService.get<string>('app.apiVersion', 'v1');
  const corsOrigin = configService.get<string>('app.corsOrigin', '*');
  const swaggerEnabled = configService.get<boolean>('app.swaggerEnabled', true);
  const nodeEnv = configService.get<string>('app.nodeEnv', 'development');

  // ── Prefijo global ───────────────────────────────────────
  app.setGlobalPrefix(`${apiPrefix}/${apiVersion}`);

  // ── CORS ─────────────────────────────────────────────────
  app.enableCors({
    origin: corsOrigin === '*' ? true : corsOrigin.split(',').map((o) => o.trim()),
    methods: ['GET', 'HEAD', 'PUT', 'PATCH', 'POST', 'DELETE', 'OPTIONS'],
    allowedHeaders: ['Content-Type', 'Authorization', 'X-Tenant-ID'],
    credentials: true,
  });

  // ── ValidationPipe global ────────────────────────────────
  app.useGlobalPipes(
    new ValidationPipe({
      whitelist: true,           // Elimina propiedades no definidas en el DTO
      forbidNonWhitelisted: true, // Lanza error si hay propiedades extra
      transform: true,            // Transforma los tipos automáticamente (string → number)
      transformOptions: {
        enableImplicitConversion: true,
      },
    }),
  );

  // ── Swagger ──────────────────────────────────────────────
  if (swaggerEnabled) {
    const swaggerConfig = new DocumentBuilder()
      .setTitle('SIGECUR API')
      .setDescription(
        `## Sistema de Gestión de Cursos\n\nBackend REST API.\n\n**Autenticación:** Bearer Token (JWT)\n\n- \`POST /${apiPrefix}/${apiVersion}/auth/login\` → obtener access + refresh token\n- Incluir en header: \`Authorization: Bearer <accessToken>\``,
      )
      .setVersion('1.0.0')
      .addBearerAuth(
        {
          type: 'http',
          scheme: 'bearer',
          bearerFormat: 'JWT',
          description: 'Access Token JWT. Obtenlo en /auth/login',
        },
        'bearer',
      )
      .addTag('auth', 'Autenticación y gestión de sesión')
      .addTag('users', 'Gestión de usuarios')
      .addTag('health', 'Estado del sistema')
      .build();

    const document = SwaggerModule.createDocument(app, swaggerConfig);
    SwaggerModule.setup(`${apiPrefix}/docs`, app, document, {
      swaggerOptions: {
        persistAuthorization: true,
        tagsSorter: 'alpha',
        operationsSorter: 'alpha',
      },
    });
  }

  // ── Start ────────────────────────────────────────────────
  await app.listen(port);

  Logger.log(`━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`, 'Bootstrap');
  Logger.log(`  SIGECUR API running`, 'Bootstrap');
  Logger.log(`  Environment : ${nodeEnv}`, 'Bootstrap');
  Logger.log(`  Port        : ${port}`, 'Bootstrap');
  Logger.log(`  Base URL    : http://localhost:${port}/${apiPrefix}/${apiVersion}`, 'Bootstrap');
  if (swaggerEnabled) {
    Logger.log(`  Swagger     : http://localhost:${port}/${apiPrefix}/docs`, 'Bootstrap');
  }
  Logger.log(`━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`, 'Bootstrap');
}

bootstrap().catch((error) => {
  Logger.error('Fatal error during bootstrap', error, 'Bootstrap');
  process.exit(1);
});
