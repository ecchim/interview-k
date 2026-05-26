import { TestBed } from '@angular/core/testing';

import { OverdueLoansService } from './overdue-loans.service';

describe('OverdueLoansService', () => {
  let service: OverdueLoansService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OverdueLoansService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
