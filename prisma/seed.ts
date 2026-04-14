import { PrismaClient } from '@prisma/client';
import * as bcrypt from 'bcryptjs';

const prisma = new PrismaClient();

async function main(): Promise<void> {
  console.log('Starting seed...');

  // Crear roles base
  const adminRole = await prisma.role.upsert({
    where: { name: 'ADMIN' },
    update: {},
    create: {
      name: 'ADMIN',
      description: 'Administrador del sistema con acceso total',
    },
  });

  const userRole = await prisma.role.upsert({
    where: { name: 'USER' },
    update: {},
    create: {
      name: 'USER',
      description: 'Usuario estándar del sistema',
    },
  });

  console.log(`Roles created: ${adminRole.name}, ${userRole.name}`);

  // Crear permisos base
  const permissions = [
    { name: 'users:read', resource: 'users', action: 'read', description: 'Ver usuarios' },
    { name: 'users:write', resource: 'users', action: 'write', description: 'Crear y editar usuarios' },
    { name: 'users:delete', resource: 'users', action: 'delete', description: 'Eliminar usuarios' },
    { name: 'roles:read', resource: 'roles', action: 'read', description: 'Ver roles' },
    { name: 'roles:write', resource: 'roles', action: 'write', description: 'Crear y editar roles' },
  ];

  for (const perm of permissions) {
    const created = await prisma.permission.upsert({
      where: { name: perm.name },
      update: {},
      create: perm,
    });
    // Asignar todos los permisos al rol ADMIN
    await prisma.rolePermission.upsert({
      where: { roleId_permissionId: { roleId: adminRole.id, permissionId: created.id } },
      update: {},
      create: { roleId: adminRole.id, permissionId: created.id },
    });
  }

  console.log(`Permissions created and assigned to ADMIN`);

  // Crear usuario administrador inicial
  const hashedPassword = await bcrypt.hash('Admin1234!', 12);
  const adminUser = await prisma.user.upsert({
    where: { email: 'admin@sigecur.local' },
    update: {},
    create: {
      email: 'admin@sigecur.local',
      password: hashedPassword,
      firstName: 'Admin',
      lastName: 'Sistema',
      isActive: true,
    },
  });

  await prisma.userRole.upsert({
    where: { userId_roleId: { userId: adminUser.id, roleId: adminRole.id } },
    update: {},
    create: { userId: adminUser.id, roleId: adminRole.id },
  });

  console.log(`Admin user created: ${adminUser.email}`);
  console.log('Seed completed successfully');
}

main()
  .catch((error) => {
    console.error('Seed error:', error);
    process.exit(1);
  })
  .finally(async () => {
    await prisma.$disconnect();
  });
