// app.ts
import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true, // Ensure it's standalone
  imports: [RouterOutlet], // Remove ReportViewerComponent from here
  templateUrl: './app.html' // Use the external HTML file with the sidebar
})
export class App {
  protected readonly title = signal('ReportingUI');
}