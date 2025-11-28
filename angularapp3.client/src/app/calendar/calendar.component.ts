import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import Calendar from '@toast-ui/calendar';
import '@toast-ui/calendar/dist/toastui-calendar.min.css';
import { Observable } from 'rxjs';

export interface SchoolEvent {
  id: number;
  name: string;
  description: string;
  startDate: string;
  endDate: string;
}

@Component({
  selector: 'app-calendar',
  standalone: false,
  templateUrl: './calendar.component.html',
  styleUrl: './calendar.component.css'
})
export class CalendarComponent implements OnInit {
  calendar: any;
  eventsApiUrl: string = "https://localhost:7211/api/Calendar/getEvents";
  
  constructor(private http: HttpClient) {}

  monthElement!: HTMLHeadingElement;
  months: string[] = ["Styczeń", "Luty", "Marzec", "Kwiecień", "Maj", "Czerwiec", "Lipiec", "Sierpień", "Wrzesień", "Październik", "Listopad", "Grudzień"]

  ngOnInit(): void {
    this.calendar = new Calendar('#calendar', {
      defaultView: 'month',
      gridSelection: false,
      isReadOnly: true,
      useDetailPopup: true,
    });

    this.GetEvents().subscribe({
      next: (data) => {
        let calendarEvents: any[] = []

        data.forEach(ev => {
          calendarEvents.push({
            id: ev.id,
            calendarId: '1',
            title: ev.name,
            category: 'allday',
            start: ev.startDate,
            end: ev.endDate,
            isReadOnly: true,
            body: ev.description,
            attendees: null
          })
        });

        this.calendar.createEvents(calendarEvents)
      },
      error: (err) => {
        console.log("dszd");
      }
    })

    this.monthElement  = document.getElementById("month") as HTMLHeadingElement;
    this.monthElement.innerText = this.months[this.calendar.getDate().getMonth()] + " " + this.calendar.getDate().getFullYear()

    /*this.calendar.createEvents([
      {
        id: '1',
        calendarId: '1',
        title: 'my event',
        category: 'allday',
        dueDateClass: '',
        start: '2025-11-14T22:30:00+09:00',
        end: '2025-11-14T02:30:00+09:00',
      },
      {
        id: '2',
        calendarId: '1',
        title: 'second event',
        category: 'allday',
        dueDateClass: '',
        start: '2025-11-13T22:30:00+09:00',
        end: '2025-11-13T02:30:00+09:00',
      },
    ]);*/
  }

  GetEvents(): Observable<SchoolEvent[]> {
    return this.http.get<SchoolEvent[]>(this.eventsApiUrl);
  }

  NextMonth() {
    this.calendar.setDate(this.calendar.getDate().addMonth(1))
    this.monthElement.innerText = this.months[this.calendar.getDate().getMonth()]+ " " + this.calendar.getDate().getFullYear()
  }

  PreviousMonth() {
    this.calendar.setDate(this.calendar.getDate().addMonth(-1))
    this.monthElement.innerText = this.months[this.calendar.getDate().getMonth()]+ " " + this.calendar.getDate().getFullYear()
  }

  GoToToday() {
    this.calendar.setDate(new Date())
    this.monthElement.innerText = this.months[this.calendar.getDate().getMonth()]+ " " + this.calendar.getDate().getFullYear()
  }
}
