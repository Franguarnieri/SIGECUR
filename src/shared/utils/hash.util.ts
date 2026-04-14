import { createHash } from 'crypto';
import * as bcrypt from 'bcryptjs';

// ============================================================
// Utilidades de hashing.
// - Passwords: bcryptjs (salt rounds configurable)
// - Tokens opacos: SHA-256 (rápido, sin salt; aceptable para tokens aleatorios)
// ============================================================

export async function hashPassword(password: string, saltRounds = 12): Promise<string> {
  return bcrypt.hash(password, saltRounds);
}

export async function comparePasswords(plain: string, hashed: string): Promise<boolean> {
  return bcrypt.compare(plain, hashed);
}

/**
 * Hashea un token opaco (UUID) con SHA-256.
 * Se usa para almacenar refresh tokens sin guardar el valor raw.
 */
export function hashToken(token: string): string {
  return createHash('sha256').update(token).digest('hex');
}
