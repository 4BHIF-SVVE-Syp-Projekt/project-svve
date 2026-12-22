import { Injectable, signal } from '@angular/core';

export interface User {
  id: number;
  name: string;
  email: string;
  password : string;
  joinDate: string;
  addresses: number[];
}

@Injectable({ providedIn: 'root' })
export class UserService {
  users = signal<User[]>(JSON.parse(localStorage.getItem('users') ?? '[]'));

  add(user: User): void {
    this.save([...this.users(), user]);
  }

  delete(id: number): void {
    this.save(this.users().filter((user) => user.id !== id));
  }

  private save(users: User[]): void {
    this.users.set(users);
    localStorage.setItem('users', JSON.stringify(users));
  }
}
