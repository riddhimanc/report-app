// src/app/report-viewer/report-viewer.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgApexchartsModule } from 'ng-apexcharts';
import { AgGridModule } from 'ag-grid-angular';
import { ReportService } from '../services/report.service';
import { ActivatedRoute } from '@angular/router';
import { AgGridAngular } from 'ag-grid-angular';
import { ModuleRegistry, AllCommunityModule } from 'ag-grid-community';


// --- REGISTER THE MODULES HERE ---
ModuleRegistry.registerModules([AllCommunityModule]);

@Component({
  selector: 'app-report-viewer',
  templateUrl: './report-viewer.component.html',
  styleUrls: ['./report-viewer.component.css'],
  standalone: true,
  imports: [NgApexchartsModule, CommonModule, AgGridModule]
})
export class ReportViewerComponent implements OnInit {
  reportId: string = ''; // This could come from a route param
  rowData: any[] = [];
  columnDefs: any[] = [];
  chartOptions: any;
  
  defaultColDef = { sortable: true, filter: true, resizable: true };

  constructor(private route: ActivatedRoute,private reportService: ReportService) {}

  ngOnInit() {
  this.route.params.subscribe(params => {
    this.reportId = params['id'];
    if (this.reportId) { // Only load if we have an ID
      this.loadReport();
    }
  });
}

loadReport() {
  this.reportService.getReportData(this.reportId).subscribe({
    next: (data: any[]) => {
      this.rowData = data;
      if (data && data.length > 0) {
        // 1. Set Columns
        this.columnDefs = Object.keys(data[0]).map(key => ({
          field: key,
          headerName: key.replace(/_/g, ' ').toUpperCase(),
          sortable: true,
          filter: true
        }));

        // 2. Set Chart
        this.setupChart(data); // Call this to make the chart appear!
      }
    },
    error: (err) => console.error('Failed to load report data:', err)
  });
}

  setupChart(data: any[]) {
    const labels = data.map(item => Object.values(item)[0]); // e.g., Category
    const values = data.map(item => Object.values(item)[1]); // e.g., Total Amount

    this.chartOptions = {
      series: [{ name: 'Value', data: values }],
      chart: { type: 'bar', height: 350 },
      labels: labels
    };
  }

  export() {
    this.reportService.downloadExcel(this.reportId);
  }
}