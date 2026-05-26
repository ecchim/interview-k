import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OverdueLoansPage } from './overdue-loans-page.component';

describe('OverdueLoansPage', () => {
  let component: OverdueLoansPage;
  let fixture: ComponentFixture<OverdueLoansPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OverdueLoansPage],
    }).compileComponents();

    fixture = TestBed.createComponent(OverdueLoansPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
