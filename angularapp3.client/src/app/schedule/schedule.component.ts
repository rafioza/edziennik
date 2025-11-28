import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import Calendar from '@toast-ui/calendar';
import '@toast-ui/calendar/dist/toastui-calendar.min.css';
import { Observable } from 'rxjs';
import { isTeacher } from '../grades/grades.component';

export interface Lesson {
  id: number;
  start: string;
  end: string;
  subjectName: string;
  teacherFirstName: string;
  teacherLastName: string;
  classroom: string;
  dayOfWeek: number;
}
export interface Schedule{
  id: number,
  classId: number,
  className: string,
  lessons:Lesson[]
}

@Component({
  selector: 'app-schedule',
  standalone: false,
  templateUrl: './schedule.component.html',
  styleUrl: './schedule.component.css'
})
export class ScheduleComponent {
  schedule: Schedule[]=[];
calendar: any;
  eventsApiUrl: string = "https://localhost:7211/api/Calendar/getEvents";
  
  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.calendar = new Calendar('#calendar', {
      defaultView: 'week',
      isReadOnly: true,
      useDetailPopup: true,
      week: {
        workweek: true,
        taskView: false,
        hourStart: 7,
        hourEnd: 18,
        eventView: ["time"],
      }
    });
    this.GetSchedule().subscribe({
      next: (data) => {
        
        this.schedule = data;
        this.schedule.forEach(element => {
            element.lessons.forEach(e=>{
              let calendarEvents = [];
              let DayOfWeek = new Date().getDay();
              let DayOfMonth = new Date().getDate();
              let Year = new Date().getFullYear()
              let date2 = new Date().getMonth()+1;
              let start = "";
              let end = "";
             
                start=Year+"-"+date2+"-"+(DayOfMonth-DayOfWeek+e.dayOfWeek)+" "+e.start
                end=Year+"-"+date2+"-"+(DayOfMonth-DayOfWeek+e.dayOfWeek)+" "+e.end
                console.log(start)
              
              
              //console.log(date2)
              calendarEvents.push({
                id: e.id,
                calendarId: '1',
                title: e.subjectName,
                category: 'time',
                start: start,
                end: end,
                location: "Sala: " + e.classroom,
                attendees: [e.teacherFirstName + " " + e.teacherLastName],
                isReadOnly: true
              })

              this.calendar.createEvents(calendarEvents)
            })
            
        });
        
      },
      error: (err) => {
        console.log("dszd");
      }
    });
    }
    GetSchedule() : Observable <Schedule[]>{
    let url = "https://localhost:7211/api/Calendar/getSchedule/";
    return this.http.get<Schedule[]>(url);
  }

  CanAddGrades() : boolean {
      return isTeacher();
    }
  }
  
