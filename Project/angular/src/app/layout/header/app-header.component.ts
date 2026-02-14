import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService, ConfigStateService, SessionStateService } from '@abp/ng.core';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <header class="app-header">
      <div class="header-container">
        <!-- Logo -->
        <div class="header-logo">
          <a routerLink="/" class="logo-link">
            <i class="fas fa-crown"></i>
            <span class="logo-text">EventGate</span>
            <span class="logo-text-arabic">بوابة الفعاليات</span>
          </a>
        </div>

        <!-- Navigation -->
        <nav class="header-nav" [class.mobile-menu-open]="mobileMenuOpen">
          <ul class="nav-list">
            @if (!isAuthenticated) {
              <li class="nav-item">
                <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}" class="nav-link">
                  <i class="fas fa-home"></i>
                  <span>Home</span>
                </a>
              </li>
            } @else {
              <li class="nav-item">
                <a routerLink="/dashboard" routerLinkActive="active" class="nav-link">
                  <i class="fas fa-tachometer-alt"></i>
                  <span>Dashboard</span>
                </a>
              </li>
              @if (hasRole('Company')) {
                <li class="nav-item">
                  <a routerLink="/company" routerLinkActive="active" class="nav-link">
                    <i class="fas fa-building"></i>
                    <span>My Company</span>
                  </a>
                </li>
                <li class="nav-item">
                  <a routerLink="/events" routerLinkActive="active" class="nav-link">
                    <i class="fas fa-calendar-alt"></i>
                    <span>Events</span>
                  </a>
                </li>
              }
              @if (hasRole('Vendor')) {
                <li class="nav-item">
                  <a routerLink="/vendor" routerLinkActive="active" class="nav-link">
                    <i class="fas fa-store"></i>
                    <span>My Profile</span>
                  </a>
                </li>
                <li class="nav-item">
                  <a routerLink="/opportunities" routerLinkActive="active" class="nav-link">
                    <i class="fas fa-search"></i>
                    <span>Opportunities</span>
                  </a>
                </li>
              }
              @if (hasRole('Admin')) {
                <li class="nav-item">
                  <a routerLink="/admin" routerLinkActive="active" class="nav-link">
                    <i class="fas fa-cog"></i>
                    <span>Admin</span>
                  </a>
                </li>
              }
            }
          </ul>
        </nav>

        <!-- Actions -->
        <div class="header-actions">
          @if (!isAuthenticated) {
            <button (click)="login()" class="btn btn-outline">
              <i class="fas fa-sign-in-alt"></i>
              <span>Sign In</span>
            </button>
            <a routerLink="/account/register" class="btn btn-primary">
              <i class="fas fa-user-plus"></i>
              <span>Register</span>
            </a>
          } @else {
            <!-- Notifications -->
            <button class="icon-btn" title="Notifications">
              <i class="fas fa-bell"></i>
              @if (notificationCount > 0) {
                <span class="badge">{{ notificationCount }}</span>
              }
            </button>

            <!-- Messages -->
            <button class="icon-btn" title="Messages">
              <i class="fas fa-envelope"></i>
              @if (messageCount > 0) {
                <span class="badge">{{ messageCount }}</span>
              }
            </button>

            <!-- User Menu -->
            <div class="user-menu" (click)="toggleUserMenu()">
              <div class="user-avatar">
                <i class="fas fa-user"></i>
              </div>
              <span class="user-name">{{ currentUser?.userName }}</span>
              <i class="fas fa-chevron-down"></i>

              @if (userMenuOpen) {
                <div class="user-dropdown">
                  <a routerLink="/account/manage" class="dropdown-item">
                    <i class="fas fa-user-cog"></i>
                    <span>Profile Settings</span>
                  </a>
                  <a routerLink="/wallet" class="dropdown-item">
                    <i class="fas fa-wallet"></i>
                    <span>Wallet</span>
                  </a>
                  <div class="dropdown-divider"></div>
                  <button (click)="logout()" class="dropdown-item">
                    <i class="fas fa-sign-out-alt"></i>
                    <span>Logout</span>
                  </button>
                </div>
              }
            </div>
          }

          <!-- Mobile Menu Toggle -->
          <button class="mobile-menu-btn" (click)="toggleMobileMenu()">
            <i [class]="mobileMenuOpen ? 'fas fa-times' : 'fas fa-bars'"></i>
          </button>
        </div>
      </div>
    </header>
  `,
  styleUrls: ['./app-header.component.scss']
})
export class AppHeaderComponent implements OnInit {
  private authService = inject(AuthService);
  private configState = inject(ConfigStateService);
  private sessionState = inject(SessionStateService);
  private router = inject(Router);

  mobileMenuOpen = false;
  userMenuOpen = false;
  notificationCount = 0;
  messageCount = 0;

  get isAuthenticated() {
    return this.authService.isAuthenticated;
  }

  get currentUser() {
    return this.configState.getOne('currentUser');
  }

  ngOnInit() {
    // Initialize notification and message counts
    // These would be fetched from your services
  }

  hasRole(role: string): boolean {
    const currentUser = this.currentUser;
    return currentUser?.roles?.includes(role) ?? false;
  }

  login() {
    this.authService.navigateToLogin();
  }

  logout() {
    this.authService.logout().subscribe(() => {
      this.router.navigate(['/']);
    });
  }

  toggleMobileMenu() {
    this.mobileMenuOpen = !this.mobileMenuOpen;
    this.userMenuOpen = false;
  }

  toggleUserMenu() {
    this.userMenuOpen = !this.userMenuOpen;
  }
}
