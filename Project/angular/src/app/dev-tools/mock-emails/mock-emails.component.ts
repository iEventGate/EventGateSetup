import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MockEmailService } from '../../proxy/emailing/mock-email.service';
import { MockEmailDto } from '../../proxy/emailing/dtos/models';

@Component({
  selector: 'app-mock-emails',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './mock-emails.component.html',
  styleUrls: ['./mock-emails.component.scss']
})
export class MockEmailsComponent implements OnInit {
  emails: MockEmailDto[] = [];
  selectedEmail: MockEmailDto | null = null;
  loading = false;
  emailCount = 0;

  constructor(private mockEmailService: MockEmailService) {}

  ngOnInit() {
    this.loadEmails();
  }

  loadEmails() {
    this.loading = true;
    this.mockEmailService.getAllEmails().subscribe({
      next: (emails) => {
        this.emails = emails;
        this.emailCount = emails.length;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading emails:', err);
        this.loading = false;
      }
    });
  }

  selectEmail(email: MockEmailDto) {
    this.selectedEmail = email;
  }

  closeEmail() {
    this.selectedEmail = null;
  }

  clearAllEmails() {
    if (confirm('Are you sure you want to clear all emails?')) {
      this.mockEmailService.clearAllEmails().subscribe({
        next: () => {
          this.emails = [];
          this.selectedEmail = null;
          this.emailCount = 0;
        },
        error: (err) => {
          console.error('Error clearing emails:', err);
        }
      });
    }
  }

  refresh() {
    this.loadEmails();
  }

  getEmailPreview(body: string, isHtml: boolean): string {
    if (isHtml) {
      // Strip HTML tags for preview
      const div = document.createElement('div');
      div.innerHTML = body;
      return div.textContent || div.innerText || '';
    }
    return body;
  }

  formatDate(date: string | Date): string {
    const d = new Date(date);
    return d.toLocaleString();
  }
}
