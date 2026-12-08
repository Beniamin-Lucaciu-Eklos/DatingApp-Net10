import { Component } from '@angular/core';
import { Register } from '../register/register';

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
export class Home {
  registerMode = false;

  toggleRegisterMode() {
    this.registerMode = !this.registerMode;
  }

  cancelRegisterMode(event: boolean) {
    this.registerMode = event;
  }
}
