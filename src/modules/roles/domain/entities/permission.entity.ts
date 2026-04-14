import { BaseEntity, BaseEntityProps } from '../../../../shared/domain/base.entity';

// ============================================================
// Entidad de dominio Permission.
// Permisos granulares por recurso + acción.
// Ejemplo: { resource: 'users', action: 'read' }
// ============================================================

export interface PermissionProps extends BaseEntityProps {
  name: string;
  resource: string;
  action: string;
  description?: string | null;
}

export class Permission extends BaseEntity {
  readonly name: string;
  readonly resource: string;
  readonly action: string;
  readonly description?: string | null;

  constructor(props: PermissionProps) {
    super(props);
    this.name = props.name;
    this.resource = props.resource;
    this.action = props.action;
    this.description = props.description ?? null;
  }

  get key(): string {
    return `${this.resource}:${this.action}`;
  }
}
