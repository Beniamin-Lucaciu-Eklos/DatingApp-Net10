import { HttpClient } from '@angular/common/http';
import { Component, inject, signal, WritableSignal } from '@angular/core';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-test-errors',
  imports: [],
  templateUrl: './test-errors.html',
  styleUrl: './test-errors.css',
})
export class TestErrors {
  baseUrl = environment.apiUrl;
  buggyUrl = `${this.baseUrl}buggy/`;
  private http = inject(HttpClient);
  validationErrors: WritableSignal<string[]> = signal([]);

  get400Error() {
    this.http.get(`${this.buggyUrl}bad-request`).subscribe(
      {
        next: response => console.log(response),
        error: error => this.writeErrorToConsole(error)
      }
    );
  }

  get401Error() {
    this.http.get(`${this.buggyUrl}auth`).subscribe(
      {
        next: response => console.log(response),
        error: error => this.writeErrorToConsole(error)
      }
    );
  }

  get404Error() {
    this.http.get(`${this.buggyUrl}not-found`).subscribe(
      {
        next: response => console.log(response),
        error: error => this.writeErrorToConsole(error)
      }
    );
  }

  get500Error() {
    this.http.get(`${this.buggyUrl}server-error`).subscribe(
      {
        next: response => console.log(response),
        error: error => this.writeErrorToConsole(error)
      }
    );
  }

  get400ValidationError() {
    this.http.post(`${this.baseUrl}account/register`, {}).subscribe(
      {
        next: response => console.log(response),
        error: error => this.writeErrorToConsole(error)
      }
    );
  }

  writeErrorToConsole(error: any) {
    console.log(error);
    this.validationErrors.set(error);
  }
}
