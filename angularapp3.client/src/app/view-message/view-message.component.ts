import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { Observable } from 'rxjs';
import { Messages } from '../messages/messages.component';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-view-message',
  standalone: false,
  templateUrl: './view-message.component.html',
  styleUrl: './view-message.component.css'
})
export class ViewMessageComponent {
 message : Messages ={} as Messages;
  constructor (private route: ActivatedRoute, private http: HttpClient) {};
ngOnInit(): void {
    let date = new Date();
    console.log(date.getDay());

    this.route.params.subscribe(params => {
      this.GetMessages(params["id"]).subscribe({
        next: (data) => {
          this.message = data;
          console.log(this.message)
          
        },
        error: (err) => {
          console.log("dszd");
        }
      });

      let readUrl = `https://localhost:7211/api/Messages/ReadMessage/${params["id"]}`;
      this.http.get(readUrl).subscribe()
    });
    
    this
  }
  
  GetMessages(id: string) : Observable<Messages> {
    //
      let ApiUrl = "https://localhost:7211/api/Messages/GetMessage/"+id;
      return this.http.get<Messages>(ApiUrl);
    //});
    
  }
}
