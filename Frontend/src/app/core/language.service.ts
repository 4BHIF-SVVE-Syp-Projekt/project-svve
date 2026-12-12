import { Injectable, signal } from '@angular/core';

export type Lang = 'hu' | 'de' | 'en';

export interface LocalizedText {
  hu: string;
  de: string;
  en: string;
}

@Injectable({ providedIn: 'root' })
export class LanguageService {
  readonly lang = signal<Lang>(this.loadInitialLang());

  readonly languages: { code: Lang; label: string }[] = [
    { code: 'hu', label: 'HU' },
    { code: 'de', label: 'DE' },
    { code: 'en', label: 'EN' },
  ];

  setLang(lang: Lang): void {
    this.lang.set(lang);
    try {
      localStorage.setItem('svve-lang', lang);
    } catch {
      // ignore storage errors
    }
  }

  pick(text: LocalizedText): string {
    return text[this.lang()];
  }

  private loadInitialLang(): Lang {
    try {
      const saved = localStorage.getItem('svve-lang');
      if (saved === 'hu' || saved === 'de' || saved === 'en') {
        return saved;
      }
    } catch {
      // ignore storage errors
    }
    return 'hu';
  }
}
