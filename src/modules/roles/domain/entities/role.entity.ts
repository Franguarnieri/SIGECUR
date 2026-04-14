import { BaseEntity, BaseEntityProps } from '../../../../shared/domain/base.entity';

// ============================================================
// Entidad de dominio Role.
// Por ahora solo capa de dominio. El módulo completo
// (controller, use-cases, repositorios) se construye en la
// siguiente iteración junto con el sistema de permisos.
// ============================================================

export interface RoleProps extends BaseEntityProps {
  name: string;
  description?: string | null;
  isActive: boolean;
}

export class Role extends BaseEntity {
  readonly name: string;
  readonly description?: string | null;
  readonly isActive: boolean;

  constructor(props: RoleProps) {
    super(props);
    this.name = props.name;
    this.description = props.description ?? null;
    this.isActive = props.isActive;
  }
}
