import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  isLoading = false;
  domainName = 'Internal Network';

  private authService = inject(AuthService);
  private router = inject(Router);

  // src/app/auth/login/login.component.ts
tryWindowsAuth() {
  this.isLoading = true;

  this.authService.loginWithWindows().subscribe({
    next: (user: any) => {
      // 1. Authentication successful
      // 2. Dashboard becomes accessible because Guard will now return true
      this.router.navigate(['/reports/sales_summary']);
      this.isLoading = false;
    },
    error: (err: unknown) => {
      this.isLoading = false;
      // Handle error...
    }
  });
}
}