import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';

class LoginData {
  public Username: string;
  public Password: string;

  constructor(username: string, password: string) {
    this.Username = username;
    this.Password = password;
  }
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private loggedIn = false;
  private apiUrl = 'https://localhost:7211/api/Auth/login';

  constructor(private http: HttpClient, private router: Router) { }

  public login(username: string, password: string) {
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    let data: LoginData = new LoginData(username, password);
    this.http.post<LoginResponse>(this.apiUrl, data, { headers }).subscribe({
      next: (response) => {
        this.loggedIn = true;
        
        alert("Logowanie OK");
        localStorage.setItem("jwt", response.token );
        localStorage.setItem("refreshToken", response.refreshToken );
        this.router.navigateByUrl("/homepage");
      },
      error: (error) => {
        this.loggedIn = false;
        alert("Błąd logowania");
      }
    });
  }

  public isLoggedIn(): boolean {
    return this.loggedIn;
  }
}
