import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OverdueLoansFilterComponent } from './overdue-loans-filter.component';

describe('OverdueLoansFilterComponent', () => {
  let component: OverdueLoansFilterComponent;
  let fixture: ComponentFixture<OverdueLoansFilterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OverdueLoansFilterComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(OverdueLoansFilterComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
