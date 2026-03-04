// src/app/services/report.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { saveAs } from 'file-saver';

@Injectable({ providedIn: 'root' })
export class ReportService {
  private apiUrl = 'http://localhost:5212/api/report';

  constructor(private http: HttpClient) {}

  getReportData(reportId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${reportId}`);
  }

  downloadExcel(reportId: string) {
    this.http.get(`${this.apiUrl}/${reportId}/export/excel`, { responseType: 'blob' })
      .subscribe(blob => saveAs(blob, `${reportId}_report.xlsx`));
  }
}