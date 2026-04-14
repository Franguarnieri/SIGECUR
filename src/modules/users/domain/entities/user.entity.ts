import { BaseEntity, BaseEntityProps } from '../../../../shared/domain/base.entity';

// ============================================================
// Entidad de dominio User.
// Sin dependencias de NestJS, Prisma ni ningún framework.
// Representa el concepto puro de "usuario" en el negocio.
// ============================================================

export interface UserProps extends BaseEntityProps {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  isActive: boolean;
  tenantId?: string | null;
}

export class User extends BaseEntity {
  readonly email: string;
  readonly password: string;
  readonly firstName: string;
  readonly lastName: string;
  readonly isActive: boolean;
  readonly tenantId?: string | null;

  constructor(props: UserProps) {
    super(props);
    this.email = props.email;
    this.password = props.password;
    this.firstName = props.firstName;
    this.lastName = props.lastName;
    this.isActive = props.isActive;
    this.tenantId = props.tenantId ?? null;
  }

  get fullName(): string {
    return `${this.firstName} ${this.lastName}`.trim();
  }

  isEnabled(): boolean {
    return this.isActive && !this.isDeleted();
  }
}
