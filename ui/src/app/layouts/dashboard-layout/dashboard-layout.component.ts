import { Component, OnInit } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
// Ensure this path exactly matches your file structure (usually auth.service)
import { AuthService } from '../../auth/auth.service'; 
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dashboard-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, CommonModule], 
  templateUrl: './dashboard-layout.html',
  styleUrls: ['./dashboard-layout.css']
})
export class DashboardLayoutComponent implements OnInit {
  constructor(public auth: AuthService) {} // public is required to access in HTML

  ngOnInit() {
    this.auth.fetchReportsMenu().subscribe({
      error: (err: any) => console.error('Error fetching menu:', err)
    });
  }
}