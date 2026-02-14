import { Component } from '@angular/core';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent {
  // Language toggle state
  lang: 'ar' | 'en' = 'ar';

  toggleLang() {
    this.lang = this.lang === 'ar' ? 'en' : 'ar';
  }
}
