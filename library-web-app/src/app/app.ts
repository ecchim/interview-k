import { Component, signal } from '@angular/core';
import { OverdueLoansPage } from "./features/overdue-loans/pages/overdue-loans-page/overdue-loans-page.component";

@Component({
  selector: 'app-root',
  imports: [OverdueLoansPage],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('library-web-app');
}
