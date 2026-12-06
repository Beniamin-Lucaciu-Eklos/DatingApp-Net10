import { Component, inject, OnInit, signal } from '@angular/core';
import { Register } from '../register/register';
import { User } from '../_models/user';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';

export interface UserOption {
  token: string;
  userName: string;
}

@Component({
  selector: 'app-home',
  imports: [Register],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  http = inject(HttpClient);
  registerMode = false;
  users = signal<User[]>([]);

  ngOnInit(): void {
    this.getUsers();
  }

  toggleRegisterMode() {
    this.registerMode = !this.registerMode;
  }

  cancelRegisterMode(event: boolean) {
    this.registerMode = event;
  }

  getUsers() {
    this.http.get<UserOption[]>('https://localhost:5001/api/users')
      .pipe(
        map(response => response.map(u => ({
          username: u.userName,
          token: u.token
        }))))
      .subscribe({
        next: (response) => {
          this.users.set(response);
        },
        error: (error) => console.log(error)
      });
  }
}
