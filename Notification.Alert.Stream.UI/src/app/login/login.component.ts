import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  url = 'https://localhost:7058/api/Notification/';
  private http = inject(HttpClient);
  private router = inject(Router);

  loginUser(user: any) {
    return this.http.post<{token: string, message: string }>(this.url + 'login', user, {withCredentials: true});
  }

  loginData = {
    email: '',
    password: '',
  };

  login() {
    this.loginUser(this.loginData).subscribe({
      next: (res) => {
        localStorage.setItem("auth_token", res.token);
        this.router.navigate(['/dashboard']);
        // console.log('Session Storage: ', sessionStorage);
        // console.log('Local Storage: ', localStorage);
        // console.log(sessionStorage.getItem('token'));
        // console.log(localStorage.getItem('user'));
      },
      error: (err) => alert(err.error.message),
    });
  }
}
