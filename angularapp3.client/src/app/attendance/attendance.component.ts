import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { AuthService } from '../auth.service';
import { JwtHelperService } from '@auth0/angular-jwt';
import { Observable } from 'rxjs';
import { Class, isTeacher, SchoolSubject, Student } from '../grades/grades.component';

export interface Attendance{
  id:number;
  type:number;
  student:string;
  subject:string;
  date: string;
}
export interface AttendaceForDate{
  date: string;
  attendances: Attendance[];
  excusedCount: number;
  absentCount: number;
  lateCount: number;
  exemptCount: number;
}

export interface StudentWithAttendance extends Student {
  attendance?: string;
}

@Component({
  selector: 'app-attendance',
  standalone: false,
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.css'
})
export class AttendanceComponent implements OnInit{
  ViewClassStudents="";
  ClassSelected :boolean = false;
  ClassSelected2 :boolean = false;
  ViewClassId="";
  ViewStudentId ="";
  StudentsOfClass : Student[]=[]
  StudentsOfClass2 : StudentWithAttendance[]=[]
  classes : Class[]=[];
  names: string[]=["o","nb","sp","u","zw"];
  attendance: AttendaceForDate[]=[];
  subjects: SchoolSubject[]=[];
  AttendanceSubject: string="";
  isteacher =false;
  totalExcused = 0;
  totalAbsent = 0;
  totalLate = 0;
  totalExempt = 0;

  constructor(private http: HttpClient, private authService: AuthService,private jwtHelper: JwtHelperService) {}
  ngOnInit(): void {
    if(isTeacher()){
      this.isteacher=true;
      this.ShowClasses().subscribe({
              next:(data)=>{
                this.classes=data;
              }
            })
      this.GetSubjects().subscribe({
        next: (data) => {
          this.subjects = data;
        }
      })
    }else{
      const url = "https://localhost:7211/api/Attendance/GetAttendanceForDates";
      this.http.get<AttendaceForDate[]>(url).subscribe({
        next: (data) => {
          this.attendance = data;
          console.log(data);
          this.totalExcused = this.attendance.reduce((s, a) => s + a.excusedCount, 0);
          this.totalAbsent = this.attendance.reduce((s, a) => s + a.absentCount, 0);
          this.totalLate = this.attendance.reduce((s, a) => s + a.lateCount, 0);
          this.totalExempt = this.attendance.reduce((s, a) => s + a.exemptCount, 0);
        }
      })
    }
   
      

    }
    check(){
      if(this.ViewClassId!=""){
        this.GetStudents(this.ViewClassId).subscribe({
        next:(data)=>{
            this.StudentsOfClass=data;
            this.ClassSelected=true;
        }
      })
      }else{
        
        this.ClassSelected=false;
      }
    }
    ShowClasses() : Observable<Class[]>{
      let url="https://localhost:7211/api/Class/GetClasses";
      return this.http.get<Class[]>(url);
    }
    GetStudents(id: string) : Observable<Student[]> {
      let url ="https://localhost:7211/api/Students/GetStudentsOfClass/"+id;
      return this.http.get<Student[]>(url);
    }
    SubmitStudent(id: string){
      const url = "https://localhost:7211/api/Attendance/GetAttendanceForStudent/"+id;
      if(this.ViewClassId!=""&&this.ViewStudentId!=""){
        this.http.get<AttendaceForDate[]>(url).subscribe({
          next: (data) => {
            this.attendance = data;
            console.log(data);
            this.totalExcused = this.attendance.reduce((s, a) => s + a.excusedCount, 0);
            this.totalAbsent = this.attendance.reduce((s, a) => s + a.absentCount, 0);
            this.totalLate = this.attendance.reduce((s, a) => s + a.lateCount, 0);
            this.totalExempt = this.attendance.reduce((s, a) => s + a.exemptCount, 0);
          }
        })
      }else{
        this.attendance=[];
      }
    }
    SelectClass(){
      if(this.ViewClassStudents!=""){
        this.GetStudents(this.ViewClassStudents).subscribe({
        next:(data)=>{
            this.StudentsOfClass2=data;
            this.ClassSelected2=true;
        }
      })
      } else {
        this.ClassSelected2=false;
      }
    }

    SendAttendance() {
      if(this.ViewClassStudents!=""){
        const payload = this.StudentsOfClass2.map(s => ({
          studentId: s.id,
          type: parseInt(s.attendance ?? "0"),
          date: new Date().toISOString(), // lub selectedDate jeśli masz
          subjectId: Number(this.AttendanceSubject)
        }));

      this.http.post("https://localhost:7211/api/Attendance/AddAttendance", payload)
        .subscribe({
          next: () => alert("Zapisano!"),
          error: err => console.error(err)
        });
      }
    }

    GetSubjects() : Observable<SchoolSubject[]>  {
      const subjectsUrl = 'https://localhost:7211/api/Subjects/subjects'; 
      return this.http.get<SchoolSubject[]>(subjectsUrl);
    }
}
