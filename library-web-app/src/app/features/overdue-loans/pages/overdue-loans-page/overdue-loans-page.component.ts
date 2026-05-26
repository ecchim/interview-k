import { Component } from '@angular/core';
import { OverdueLoansListComponent } from '../../components/overdue-loans-list/overdue-loans-list.component';
import { OverdueLoansFilterComponent } from "../../components/overdue-loans-filter/overdue-loans-filter.component";

@Component({
  selector: 'app-overdue-loans-page',
  imports: [OverdueLoansListComponent, OverdueLoansFilterComponent],
  templateUrl: './overdue-loans-page.component.html',
  styleUrl: './overdue-loans-page.component.css',
})
export class OverdueLoansPage {
  public genreFilter = '';
  public borrowerFilter = '';

  public onGenreChange(value: string) {
    this.genreFilter = value;
  }

  public onBorrowerChange(value: string) {
    this.borrowerFilter = value;
  }
}
