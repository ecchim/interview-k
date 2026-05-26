import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OverdueLoansResponse } from '../models/overdue-loans-response.model';

@Injectable({
  providedIn: 'root',
})
export class OverdueLoansService {
  private httpClient = inject(HttpClient);
  private url = "https://localhost:7113/api/GetOverdueLoans"

  // Prinzipiell wäre hier auch ein Promise denkbar,
  // da die Daten nur einmal initial abgerufen werden.
  // Observable ist aber "Angular"-typischer und bietet prinzipiell mehr Funktionen.
  getOverdueLoans(): Observable<OverdueLoansResponse> {
    return this.httpClient.get<OverdueLoansResponse>(this.url);
  }
}
