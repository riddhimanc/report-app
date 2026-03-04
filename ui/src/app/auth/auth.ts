import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  // Using a Signal for a modern, fluid way to track the username
  currentUser = signal<string | null>(localStorage.getItem('username'));

  login(name: string) {
    localStorage.setItem('isLoggedIn', 'true');
    localStorage.setItem('username', name);
    this.currentUser.set(name);
  }

  logout() {
    localStorage.clear();
    this.currentUser.set(null);
    window.location.href = '/login'; // Full refresh to clear states
  }
}