import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OverdueLoansListComponent } from './overdue-loans-list.component';

describe('OverdueLoansListComponent', () => {
  let component: OverdueLoansListComponent;
  let fixture: ComponentFixture<OverdueLoansListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OverdueLoansListComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(OverdueLoansListComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
