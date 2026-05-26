import { Component, Input, computed, inject, signal} from '@angular/core';
import { OverdueLoansService } from '../../../../core/services/overdue-loans.service';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of, startWith } from 'rxjs';
import { OverdueLoansResponse } from '../../../../core/models/overdue-loans-response.model';

type State =
  | { status: 'loading' }
  | { status: 'success'; data: OverdueLoansResponse }
  | { status: 'error'; message: string };

@Component({
  selector: 'app-overdue-loans-list',
  templateUrl: './overdue-loans-list.component.html',
  styleUrl: './overdue-loans-list.component.css',
})
export class OverdueLoansListComponent {
  private service = inject(OverdueLoansService);

  private loanResponse = toSignal(
    this.service.getOverdueLoans().pipe(
      map((data): State => ({
        status: 'success',
        data
      })),

      startWith({
        status: 'loading'
      } satisfies State),

      catchError(ex =>
        of({
          status: 'error',
          message: 'Failed to load overdue loans: ' + ex.message
        } satisfies State)
      )
    )
  );


  private genreFilterSignal = signal('');
  private borrowerFilterSignal = signal('');

  @Input()
  set genreFilter(value: string) {
    this.genreFilterSignal.set(value);
  }

  @Input()
  set borrowerFilter(value: string) {
    this.borrowerFilterSignal.set(value);
  }


  public loading = computed(() =>
    this.loanResponse()?.status === 'loading'
  );

  public error = computed(() =>
    this.loanResponse()?.status === 'error'
  );

  public errorMessage = computed(() => {
    const state = this.loanResponse();
    if (state?.status !== 'error') return '';
    return state.message;
  });


  public overdueLoans = computed(() => {
    const state = this.loanResponse();
    if (state?.status !== 'success') return [];
    return state.data.overdueLoans;
  });

  public parseErrors = computed(() =>  {
      const state = this.loanResponse();
      if (state?.status !== 'success') return [];
      return state.data.parseErrors;
    }
  );
  


  public filteredOverDueLoans = computed(() => {
    const genre = this.genreFilterSignal().toLowerCase();
    const borrower = this.borrowerFilterSignal().toLowerCase();

    return this.overdueLoans().filter(item => {
      const matchesGenre =
        !genre ||
        item.book.genre.toLowerCase().includes(genre);

      const matchesBorrower =
        !borrower ||
        item.loan.borrower.name.toLowerCase().includes(borrower);

      return matchesGenre && matchesBorrower;
    });
  });
}