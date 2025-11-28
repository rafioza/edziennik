import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable } from 'rxjs';
import { Attendance } from '../attendance/attendance.component';

@Component({
  selector: 'app-view-attendance',
  standalone: false,
  templateUrl: './view-attendance.component.html',
  styleUrl: './view-attendance.component.css'
})
export class ViewAttendanceComponent implements OnInit {
  attendance!: Attendance;
  names: string[]=["Obecność","Nieobecność","Spóźnienie","Nieobecność usprawiedliwiona","Zwolnienie"];

  constructor(private route: ActivatedRoute, private http: HttpClient) { }
  
  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.GetAttendance(params["id"]).subscribe({
        next: (data) => {
          this.attendance = data;
        }
      })
    })
  }

  GetAttendance(id: string) : Observable<Attendance> {
    const url = "https://localhost:7211/api/Attendance/GetAttendance/" + id;
    return this.http.get<Attendance>(url);
  }
}
