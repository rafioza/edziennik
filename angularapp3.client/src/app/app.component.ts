import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { LoginComponent } from './login/login.component';
import { AuthService } from './auth.service';
import { JwtHelperService } from '@auth0/angular-jwt';

export function CheckMessages(http: HttpClient){
   const url = "https://localhost:7211/api/Messages/GetUnreadMessages";
   
   return http.get<number>(url)
}


// import { TableModule } from 'primeng/table';
export interface Teacher {
  id: number;
  userId: number;
  name: string;
  surname: string;
}
// interface User {
//   id: number;
//   imie: string;
//   nazwisko: string;
// }
@Component({
  //imports: [LoginComponent],
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.css',
  
})

export class AppComponent implements OnInit {
  forecasts: Teacher[] = [];
  users: Teacher[]=[];
  loading= true;
  unreadMessages: number = 0;

  constructor(private http: HttpClient, private authService: AuthService,private jwtHelper: JwtHelperService) {}

  ngOnInit(): void {
    CheckMessages(this.http).subscribe({
      next: (data)=>{
        this.unreadMessages=data
      }
    })
    
  }
  
  private apiUrl = 'https://localhost:7211/teachers'; 
  getForecasts() : Observable<Teacher[]> {
    return this.http.get<Teacher[]>(this.apiUrl);
  }

  isLoggedIn(): boolean {
    const token = localStorage.getItem("jwt");
  if (token && !this.jwtHelper.isTokenExpired(token)){
    return true;
  }
  return false;
  }

  logout() {
    localStorage.removeItem("jwt");
    localStorage.removeItem("refreshToken");
  }
  

  title = 'angularapp3.client';
}
