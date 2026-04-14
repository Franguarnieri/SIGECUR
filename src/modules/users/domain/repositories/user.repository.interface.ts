import { User } from '../entities/user.entity';

// ============================================================
// Puerto (interface) del repositorio de usuarios.
// El dominio depende de esta abstracción, no de Prisma.
// La implementación concreta vive en infrastructure/.
// ============================================================

export interface CreateUserData {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  isActive?: boolean;
  tenantId?: string;
}

export interface UpdateUserData {
  firstName?: string;
  lastName?: string;
  isActive?: boolean;
  password?: string;
}

export interface FindAllUsersParams {
  page: number;
  limit: number;
  sortBy: string;
  sortOrder: 'asc' | 'desc';
  search?: string;
  isActive?: boolean;
  tenantId?: string;
}

export interface IUserRepository {
  create(data: CreateUserData): Promise<User>;
  findById(id: string): Promise<User | null>;
  findByEmail(email: string): Promise<User | null>;
  findAll(params: FindAllUsersParams): Promise<{ users: User[]; total: number }>;
  update(id: string, data: UpdateUserData): Promise<User>;
  softDelete(id: string): Promise<void>;
  existsByEmail(email: string): Promise<boolean>;
}
