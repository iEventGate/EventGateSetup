import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './app-footer.component.html',
  styleUrls: ['./app-footer.component.scss']
})
export class AppFooterComponent {
  currentYear = new Date().getFullYear();

  companyLinks = [
    { label: 'About Us', route: '/about', icon: 'fa-building' },
    { label: 'Contact', route: '/contact', icon: 'fa-envelope' },
    { label: 'Careers', route: '/careers', icon: 'fa-briefcase' }
  ];

  servicesLinks = [
    { label: 'Event Management', route: '/services/events', icon: 'fa-calendar-alt' },
    { label: 'Vendor Marketplace', route: '/services/vendors', icon: 'fa-store' },
    { label: 'Corporate Solutions', route: '/services/corporate', icon: 'fa-business-time' }
  ];

  supportLinks = [
    { label: 'Help Center', route: '/help', icon: 'fa-question-circle' },
    { label: 'Documentation', route: '/docs', icon: 'fa-book' },
    { label: 'Terms & Conditions', route: '/terms', icon: 'fa-file-contract' },
    { label: 'Privacy Policy', route: '/privacy', icon: 'fa-shield-alt' }
  ];

  socialLinks = [
    { label: 'Twitter', url: 'https://twitter.com', icon: 'fa-brands fa-twitter' },
    { label: 'LinkedIn', url: 'https://linkedin.com', icon: 'fa-brands fa-linkedin' },
    { label: 'Facebook', url: 'https://facebook.com', icon: 'fa-brands fa-facebook' },
    { label: 'Instagram', url: 'https://instagram.com', icon: 'fa-brands fa-instagram' }
  ];
}
