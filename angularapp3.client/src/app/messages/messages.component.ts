import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Component } from '@angular/core';
import { Observable, of } from 'rxjs';

export interface Messages{
  id: number;
  title: string;
  content:string;
  sender: string;
  recipientId: number;
  date: Date;
  read: boolean;
}
export interface Users{
  id:number;
  login: string;
}

@Component({
  selector: 'app-messages',
  standalone: false,
  templateUrl: './messages.component.html',
  styleUrl: './messages.component.css'
})

export class MessagesComponent {
  messages : Messages[]=[];
  users: Users[]=[];
  odbiorca="";
  Title="";
  Content="";
  constructor (private http: HttpClient) {};
ngOnInit(): void {
    
    this.GetMessages().subscribe({
      next: (data) => {
        this.messages = data;
        console.log(data)
        //console.log(this.messages)
        
      },
      error: (err) => {
        console.log("dszd");
      }
    });
    this.GetUsers().subscribe({
      next: (data) => {
        this.users = data;
        //console.log(this.users)
        
      },
      error: (err) => {
        console.log("dszd");
      }
    });
  }
  
  GetMessages() : Observable<Messages[]> {
    //let ApiUrl = "https://localhost:7211/api/Messages/GetMessages/"+localStorage.getItem("id");
    let ApiUrl = "https://localhost:7211/api/Messages/GetMessages/";
    return this.http.get<Messages[]>(ApiUrl);
  }
  GetUsers() : Observable<Users[]>{
    let url="https://localhost:7211/api/Users/GetUsers";
    return this.http.get<Users[]>(url);
  }
  SendMessage(){
      //console.log(this.Description,this.Subject,this.Grade,this.Weight)
      let AddGradeUrl ="https://localhost:7211/api/Messages/SendMessage";
      const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
     
      if (this.Title != "" && this.Content != "" && this.odbiorca != "") {
        return this.http.post(AddGradeUrl,{title: this.Title, content: this.Content, recipientId: this.odbiorca},{headers})
      }
      return of();
    }

  SubmitSendMessage(){
    this.SendMessage().subscribe({
            next: (data) => {
              console.log("działa")
              location.reload();
            },
            error: (err) => {
              console.log("dszd");
            }
          }
    )
  }
}