import { Global, Module } from '@nestjs/common';
import { PrismaService } from './prisma.service';

// ============================================================
// @Global() → Se importa una sola vez en AppModule y el
// PrismaService está disponible en todos los módulos sin
// necesidad de re-importarlo.
// ============================================================

@Global()
@Module({
  providers: [PrismaService],
  exports: [PrismaService],
})
export class PrismaModule {}
