import { Module } from '@nestjs/common';
import { USER_REPOSITORY } from './users.constants';
import { PrismaUserRepository } from './infrastructure/repositories/prisma-user.repository';
import { CreateUserUseCase } from './application/use-cases/create-user.use-case';
import { DeleteUserUseCase } from './application/use-cases/delete-user.use-case';
import { FindAllUsersUseCase } from './application/use-cases/find-all-users.use-case';
import { FindUserByEmailUseCase } from './application/use-cases/find-user-by-email.use-case';
import { FindUserByIdUseCase } from './application/use-cases/find-user-by-id.use-case';
import { UpdateUserUseCase } from './application/use-cases/update-user.use-case';
import { UsersController } from './presentation/controllers/users.controller';

@Module({
  controllers: [UsersController],
  providers: [
    // Binding del puerto (interface) a la implementación concreta
    {
      provide: USER_REPOSITORY,
      useClass: PrismaUserRepository,
    },
    // Casos de uso
    CreateUserUseCase,
    FindAllUsersUseCase,
    FindUserByIdUseCase,
    FindUserByEmailUseCase,
    UpdateUserUseCase,
    DeleteUserUseCase,
  ],
  // FindUserByIdUseCase y FindUserByEmailUseCase se exportan
  // para que AuthModule pueda usarlos sin duplicar lógica
  exports: [
    USER_REPOSITORY,
    FindUserByIdUseCase,
    FindUserByEmailUseCase,
  ],
})
export class UsersModule {}
