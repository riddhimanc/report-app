import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, tap } from 'rxjs';
import { inject } from '@angular/core'; 
import { Router } from '@angular/router'; 

// Define the structure of your report links
export interface ReportMenuItem {
  id: string;    // Matches the database 'Id' (e.g., 'sales_summary')
  label: string; // Matches the database 'DisplayName' (e.g., 'Sales Summary')
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  currentUser = signal<string | null>(localStorage.getItem('username'));
  private router = inject(Router);
  // 1. ADD THIS: Signal to store the dynamic list of reports
  reports = signal<ReportMenuItem[]>([]);

  constructor(private http: HttpClient) {}

  // 2. ADD THIS: Method to call the new C# endpoint you created
fetchReportsMenu(): Observable<ReportMenuItem[]> {
  return this.http.get<any[]>('api/Report/menu').pipe(
    tap((rawData: any[]) => { // Mark input as any[]
      const mappedData: ReportMenuItem[] = rawData.map((item: any) => ({
        // We take the Uppercase 'Id' from C# and assign it to our lowercase 'id'
        id: item.Id || item.id,        
        // We take 'Name' or 'Label' from C# and assign it to 'label'
        label: item.Name || item.Label || item.label 
      }));
      
      this.reports.set(mappedData);
    })
  );
}
  loginWithWindows(): Observable<any> {
    return of({ username: 'Report User' }).pipe(
      tap(user => {
        this.login(user.username);
      })
    );
  }

  login(userName: string) {
    localStorage.setItem('isLoggedIn', 'true');
    localStorage.setItem('username', userName);
    this.currentUser.set(userName);
  }

  logout() {
    // 1. Clear local storage
    localStorage.clear();

    // 2. Reset the Signals
    this.currentUser.set(null);
    this.reports.set([]); // Clear the sidebar data

    // 3. Redirect to login page
    this.router.navigate(['/login']);
  }
}
