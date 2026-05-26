import { Component, EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'app-overdue-loans-filter',
  imports: [],
  templateUrl: './overdue-loans-filter.component.html',
  styleUrl: './overdue-loans-filter.component.css',
})
export class OverdueLoansFilterComponent {
  // Alternativ wäre hier ein Service denkbar.
  // Macht aber erst bei mehr Components Sinn, die die Filter nutzen
  @Output() public genreFilterChange = new EventEmitter<string>();
  @Output() public borrowerFilterChange = new EventEmitter<string>();

  public updateGenre(genre: string) {
    this.genreFilterChange.emit(genre);
  }

  public updateBorrower(borrower: string) {
    this.borrowerFilterChange.emit(borrower);
  }
}
