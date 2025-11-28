import { Component } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { NgModule } from "@angular/core";
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';


@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})

export class LoginComponent {
    login: string="";
    password: string="";
    
     constructor(private authService: AuthService) {}

   

    Login(){
      
      this.authService.login(this.login, this.password);
    }
  
    TogglePassword(ele: HTMLDivElement) {
      let pass: HTMLInputElement = document.getElementById("pass") as HTMLInputElement;
      if (pass.type === "password") {
        pass.type = "text";
        ele.classList.add("clicked")
      } else {
        pass.type = "password";
        ele.classList.remove("clicked")
      }
    }
}
//localStorage.removeItem("id");