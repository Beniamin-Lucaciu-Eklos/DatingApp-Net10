import { Component, inject, OnInit } from '@angular/core';
import { Nav } from './nav/nav';
import { AccountService } from './_services/account.service';
import { User } from './_models/user';
import { Home } from './home/home';
import { RouterOutlet } from '@angular/router';


@Component({
  selector: 'app-root',
  imports: [Nav, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  accountService = inject(AccountService);
  title = 'Dating App';

  ngOnInit(): void {
    this.setCurrentUser();
  }

  setCurrentUser() {
    const userString = localStorage.getItem('user');
    if (!userString) return;

    const user: User = JSON.parse(userString);
    this.accountService.currentUser.set(user);
  }
}
