import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LiveViewPlayerComponent } from './live-view-player.component';

describe('LiveViewPlayerComponent', () => {
  let component: LiveViewPlayerComponent;
  let fixture: ComponentFixture<LiveViewPlayerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LiveViewPlayerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LiveViewPlayerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
