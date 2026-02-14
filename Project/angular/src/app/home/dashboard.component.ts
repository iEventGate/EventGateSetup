import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService, ConfigStateService } from '@abp/ng.core';

interface DashboardCard {
  title: string;
  description: string;
  icon: string;
  route: string;
  color: string;
  action: string;
}

interface TutorialStep {
  step: number;
  title: string;
  description: string;
  icon: string;
  actionText: string;
  actionRoute?: string;
  completed?: boolean;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  private authService = inject(AuthService);
  private configState = inject(ConfigStateService);

  currentUser: any;
  userRole: string = '';
  userName: string = '';
  dashboardCards: DashboardCard[] = [];
  tutorialSteps: TutorialStep[] = [];
  stats = {
    total: 0,
    active: 0,
    pending: 0,
    completed: 0
  };

  ngOnInit() {
    this.loadCurrentUser();
    this.loadDashboardData();
  }

  loadCurrentUser() {
    this.currentUser = this.configState.getOne('currentUser');
    this.userName = this.currentUser?.userName || 'User';
    this.userRole = this.getUserRole();
    this.loadTutorialSteps();
    this.loadDashboardCards();
  }

  getUserRole(): string {
    const roles = this.currentUser?.roles || [];
    if (roles.includes('Admin')) return 'Admin';
    if (roles.includes('Company')) return 'Company';
    if (roles.includes('Vendor')) return 'Vendor';
    return 'Guest';
  }

  loadTutorialSteps() {
    if (this.userRole === 'Company') {
      this.tutorialSteps = [
        {
          step: 1,
          title: 'Complete Company Profile',
          description: 'Add your company information, contact details, and business registration documents.',
          icon: 'fas fa-building',
          actionText: 'Complete Profile',
          actionRoute: '/company/profile',
          completed: false
        },
        {
          step: 2,
          title: 'Create Your First Event',
          description: 'Set up your event details including name, date, location, and ticket types.',
          icon: 'fas fa-calendar-plus',
          actionText: 'Create Event',
          actionRoute: '/events/create',
          completed: false
        },
        {
          step: 3,
          title: 'Browse and Select Vendors',
          description: 'Find qualified vendors for catering, photography, decoration, and entertainment.',
          icon: 'fas fa-store',
          actionText: 'Browse Vendors',
          actionRoute: '/vendor/browse',
          completed: false
        },
        {
          step: 4,
          title: 'Send Vendor Invitations',
          description: 'Invite selected vendors to participate in your event and receive their proposals.',
          icon: 'fas fa-envelope',
          actionText: 'Send Invitations',
          actionRoute: '/vendor/invitations',
          completed: false
        },
        {
          step: 5,
          title: 'Review and Approve Proposals',
          description: 'Review vendor proposals, compare pricing, and approve the best options for your event.',
          icon: 'fas fa-check-circle',
          actionText: 'Review Proposals',
          actionRoute: '/proposals/review',
          completed: false
        },
        {
          step: 6,
          title: 'Publish Your Event',
          description: 'Make your event live and start selling tickets to attendees.',
          icon: 'fas fa-rocket',
          actionText: 'Publish Event',
          actionRoute: '/events/publish',
          completed: false
        }
      ];
    } else if (this.userRole === 'Vendor') {
      this.tutorialSteps = [
        {
          step: 1,
          title: 'Complete Vendor Profile',
          description: 'Add your business information, services offered, portfolio, and certifications.',
          icon: 'fas fa-id-card',
          actionText: 'Complete Profile',
          actionRoute: '/vendor/profile',
          completed: false
        },
        {
          step: 2,
          title: 'Upload Your Portfolio',
          description: 'Showcase your previous work with high-quality images and detailed descriptions.',
          icon: 'fas fa-images',
          actionText: 'Upload Portfolio',
          actionRoute: '/vendor/portfolio',
          completed: false
        },
        {
          step: 3,
          title: 'Set Your Service Packages',
          description: 'Create service packages with clear pricing and deliverables for different event types.',
          icon: 'fas fa-boxes',
          actionText: 'Create Packages',
          actionRoute: '/vendor/packages',
          completed: false
        },
        {
          step: 4,
          title: 'Browse Available Events',
          description: 'Explore upcoming events from companies looking for vendors in your category.',
          icon: 'fas fa-search',
          actionText: 'Browse Events',
          actionRoute: '/events/browse',
          completed: false
        },
        {
          step: 5,
          title: 'Submit Your Proposals',
          description: 'Send detailed proposals to companies with your pricing and service details.',
          icon: 'fas fa-file-alt',
          actionText: 'Submit Proposals',
          actionRoute: '/proposals/submit',
          completed: false
        },
        {
          step: 6,
          title: 'Manage Bookings',
          description: 'Track approved bookings, manage schedules, and coordinate with event organizers.',
          icon: 'fas fa-calendar-check',
          actionText: 'View Bookings',
          actionRoute: '/bookings/manage',
          completed: false
        }
      ];
    } else if (this.userRole === 'Admin') {
      this.tutorialSteps = [
        {
          step: 1,
          title: 'System Overview',
          description: 'Monitor overall platform health, user activity, and system performance.',
          icon: 'fas fa-chart-line',
          actionText: 'View Analytics',
          actionRoute: '/admin/analytics',
          completed: true
        },
        {
          step: 2,
          title: 'Manage Users and Roles',
          description: 'Create, edit, and manage user accounts, roles, and permissions.',
          icon: 'fas fa-users-cog',
          actionText: 'Manage Users',
          actionRoute: '/identity/users',
          completed: true
        },
        {
          step: 3,
          title: 'Review Company Applications',
          description: 'Approve or reject company registration requests and verify business documents.',
          icon: 'fas fa-clipboard-check',
          actionText: 'Review Applications',
          actionRoute: '/admin/applications',
          completed: true
        },
        {
          step: 4,
          title: 'Monitor Platform Activity',
          description: 'Track events, bookings, transactions, and resolve any issues or disputes.',
          icon: 'fas fa-eye',
          actionText: 'View Activity',
          actionRoute: '/admin/monitoring',
          completed: true
        }
      ];
    }
  }

  loadDashboardCards() {
    if (this.userRole === 'Company') {
      this.dashboardCards = [
        {
          title: 'My Events',
          description: 'Create and manage your events',
          icon: 'fas fa-calendar-alt',
          route: '/events',
          color: 'saudi-green',
          action: 'View Events'
        },
        {
          title: 'Find Vendors',
          description: 'Browse qualified service providers',
          icon: 'fas fa-store',
          route: '/vendor/browse',
          color: 'trust-blue',
          action: 'Browse Vendors'
        },
        {
          title: 'Bookings',
          description: 'Manage vendor bookings',
          icon: 'fas fa-ticket-alt',
          route: '/bookings',
          color: 'warning-sand',
          action: 'View Bookings'
        },
        {
          title: 'Reports',
          description: 'View analytics and insights',
          icon: 'fas fa-chart-bar',
          route: '/reports',
          color: 'info-teal',
          action: 'View Reports'
        }
      ];
      this.stats = { total: 12, active: 8, pending: 3, completed: 1 };
    } else if (this.userRole === 'Vendor') {
      this.dashboardCards = [
        {
          title: 'My Services',
          description: 'Manage your service packages',
          icon: 'fas fa-boxes',
          route: '/vendor/services',
          color: 'saudi-green',
          action: 'Manage Services'
        },
        {
          title: 'Browse Events',
          description: 'Find events to participate in',
          icon: 'fas fa-calendar-alt',
          route: '/events/browse',
          color: 'trust-blue',
          action: 'Browse Events'
        },
        {
          title: 'My Proposals',
          description: 'Track submitted proposals',
          icon: 'fas fa-file-alt',
          route: '/proposals',
          color: 'warning-sand',
          action: 'View Proposals'
        },
        {
          title: 'My Bookings',
          description: 'Manage confirmed bookings',
          icon: 'fas fa-calendar-check',
          route: '/bookings',
          color: 'success-green',
          action: 'View Bookings'
        }
      ];
      this.stats = { total: 25, active: 18, pending: 5, completed: 2 };
    } else if (this.userRole === 'Admin') {
      this.dashboardCards = [
        {
          title: 'Users Management',
          description: 'Manage users and permissions',
          icon: 'fas fa-users',
          route: '/identity/users',
          color: 'saudi-green',
          action: 'Manage Users'
        },
        {
          title: 'Company Applications',
          description: 'Review company registrations',
          icon: 'fas fa-building',
          route: '/admin/companies',
          color: 'trust-blue',
          action: 'Review Applications'
        },
        {
          title: 'Platform Monitoring',
          description: 'Monitor system health',
          icon: 'fas fa-chart-line',
          route: '/admin/monitoring',
          color: 'info-teal',
          action: 'View Monitoring'
        },
        {
          title: 'System Settings',
          description: 'Configure platform settings',
          icon: 'fas fa-cog',
          route: '/setting-management',
          color: 'text-secondary',
          action: 'View Settings'
        }
      ];
      this.stats = { total: 245, active: 180, pending: 45, completed: 20 };
    }
  }

  loadDashboardData() {
    // In real application, load from API
  }

  get welcomeMessage(): string {
    const hour = new Date().getHours();
    const greeting = hour < 12 ? 'Good Morning' : hour < 18 ? 'Good Afternoon' : 'Good Evening';
    return `${greeting}, ${this.userName}`;
  }

  get roleDisplayName(): string {
    const roleNames: Record<string, string> = {
      'Admin': 'System Administrator',
      'Company': 'Event Organizer',
      'Vendor': 'Service Provider',
      'Guest': 'Guest User'
    };
    return roleNames[this.userRole] || this.userRole;
  }

  getProgressPercentage(): number {
    const completed = this.tutorialSteps.filter(s => s.completed).length;
    return Math.round((completed / this.tutorialSteps.length) * 100);
  }

  markStepComplete(step: TutorialStep) {
    step.completed = !step.completed;
  }
}
