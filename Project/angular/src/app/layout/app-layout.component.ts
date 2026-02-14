import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, RouterOutlet } from '@angular/router';
import { AuthService, ConfigStateService } from '@abp/ng.core';
import { LoaderBarComponent, InternetConnectionStatusComponent } from '@abp/ng.theme.shared';
import { AppHeaderComponent } from './header/app-header.component';
import { AppFooterComponent } from './footer/app-footer.component';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    RouterOutlet,
    LoaderBarComponent,
    InternetConnectionStatusComponent,
    AppHeaderComponent,
    AppFooterComponent
  ],
  template: `
    <div class="app-container">
      <abp-loader-bar />
      <app-header />
      
      <main class="app-main-content">
        <router-outlet />
      </main>
      
      <app-footer />
      <abp-internet-status />
    </div>
  `,
  styles: [`
    .app-container {
      display: flex;
      flex-direction: column;
      min-height: 100vh;
    }

    .app-main-content {
      flex: 1;
      width: 100%;
    }
  `]
})
export class AppLayoutComponent {
  private authService = inject(AuthService);
  private configState = inject(ConfigStateService);

  get isAuthenticated() {
    return this.authService.isAuthenticated;
  }

  get currentUser() {
    return this.configState.getOne('currentUser');
  }
}
