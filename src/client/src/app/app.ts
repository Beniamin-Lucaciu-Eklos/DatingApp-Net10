import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';

interface User {
  id: number;
  displayName: string;
}

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  http = inject(HttpClient);
  title = 'Dating App';
  users = signal<User[]>([]);

  ngOnInit(): void {
    this.http.get<User[]>('https://localhost:5001/api/users').subscribe({
      next: (response) => {
        this.users.set(response);
        console.log(response);
      },
      error: (error) => console.log(error)
    });
  }
}
