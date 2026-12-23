import { Injectable, inject, signal } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'maintenance-demo-user';
  private readonly currentUser = signal(sessionStorage.getItem(this.storageKey));

  readonly user = this.currentUser.asReadonly();

  login(email: string, password: string): boolean {
    if (email.trim().toLowerCase() !== 'operator@maintenance.local' || password !== 'Demo1234!') {
      return false;
    }

    sessionStorage.setItem(this.storageKey, email.trim().toLowerCase());
    this.currentUser.set(email.trim().toLowerCase());
    return true;
  }

  logout(): void {
    sessionStorage.removeItem(this.storageKey);
    this.currentUser.set(null);
  }
}

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  return auth.user() !== null ? true : router.createUrlTree(['/login']);
};
