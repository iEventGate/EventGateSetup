import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppLayoutComponent } from './layout/app-layout.component';

@Component({
  selector: 'app-root',
  template: `
    <app-layout />
  `,
  imports: [RouterOutlet, AppLayoutComponent],
})
export class AppComponent {}
