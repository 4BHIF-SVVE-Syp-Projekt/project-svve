import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LanguageService } from '../../core/language.service';
import { PageTitle } from '../../public-interface/shared/page-title/page-title';
import { UserService } from './user.service';

@Component({
  selector: 'app-user-management',
  imports: [FormsModule, PageTitle],
  templateUrl: './user-management.html',
  styleUrl: './user-management.scss',
})
export class UserManagement {
  lang = inject(LanguageService);
  service = inject(UserService);

  name = '';
  email = '';
  joinDate = '';
  password = '';
  error = '';

  showPassword = false;
  visibleId = 0;

  addresses: number[] = [];
  selectedAddresses: number[] = [];

  constructor() {
    for (let start = 1; start <= 9901; start += 100) {
      this.addresses.push(start);
    }
  }

  isTaken(start: number): boolean {
    return this.service.users().some((user) => user.addresses?.includes(start));
  }

  toggleAddress(start: number): void {
    if (this.selectedAddresses.includes(start)) {
      this.selectedAddresses = this.selectedAddresses.filter((address) => address !== start);
    } else {
      this.selectedAddresses.push(start);
    }
  }

  range(start: number): string {
    if (start === 9901) {
      return '9901–9999';
    }
    return `${start}–${start + 99}`;
  }

  add(): void {
    const name = this.name.trim();
    const nameTaken = this.service
      .users()
      .some((user) => user.name.toLowerCase() === name.toLowerCase());

    if (!name || !this.email.includes('@') || !this.password || !this.joinDate) {
      this.error = this.lang.pick({
        hu: 'Tölts ki minden mezőt helyesen.',
        de: 'Bitte alle Felder richtig ausfüllen.',
        en: 'Please fill in all fields correctly.',
      });
    } else if (this.selectedAddresses.length === 0) {
      this.error = this.lang.pick({
        hu: 'Válassz legalább egy címtartományt.',
        de: 'Bitte mindestens einen Adressbereich auswählen.',
        en: 'Please choose at least one address range.',
      });
    } else if (nameTaken) {
      this.error = this.lang.pick({
        hu: 'Ez a név már foglalt.',
        de: 'Dieser Name ist bereits vergeben.',
        en: 'This name is already taken.',
      });
    } else {
      this.service.add({ id: Date.now(), name, email: this.email, password : this.password, joinDate: this.joinDate, addresses: this.selectedAddresses });
      this.name = '';
      this.email = '';
      this.joinDate = '';
      this.password = ''
      this.selectedAddresses = [];
      this.error = '';
    }
  }
}
