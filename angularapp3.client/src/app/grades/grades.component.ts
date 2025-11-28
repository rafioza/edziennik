import { NumberSymbol } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { Observable, of, Subject } from 'rxjs';
import { jwtDecode } from 'jwt-decode';
// import { TableModule } from 'primeng/table';

export function isTeacher() {
   const token = localStorage.getItem("jwt");
    //console.log(token);
    if (!token) return false;
    const decoded: any = jwtDecode(token);
    //console.log(decoded);
    if (!decoded) return false;
    return decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] == "Teacher";
}

export interface Class{
  id: number;
  name: string;
  //tutorId: string;
}

export interface SchoolSubject {
  id: number;
  name: string;
}

export interface Grade {
  id: number;
  mark: number;
  weight: number;
  description: string;
  subjectId: number;
  date: string;
}

export interface Student {
  id: number;
  name: string;
  surname: string;
}

export interface ClassOfStudents {
  classId: number;
  studentName: string;
  studentSurname: string;
  grades: Grade[];
}

class SubjectGrades {
  subjectId: number;
  subjectName: string;
  grades: Grade[];

  constructor(id: number, name: string, grades: Grade[]) {
    this.subjectName = name;
    this.subjectId = id;
    this.grades = grades;
  }
}

@Component({
  selector: 'app-grades',
  standalone: false,
  templateUrl: './grades.component.html',
  styleUrl: './grades.component.css',

})
export class GradesComponent implements OnInit {
  private apiUrl = 'https://localhost:7211/api/Grades/grades'; 
  private subjectsUrl = 'https://localhost:7211/api/Subjects/subjects'; 
  private subjectGradesUrl = 'https://localhost:7211/api/Grades/subjectGrades';
  Grade="";
  Weight="";
  Description="";
  Subject="";
  Student="";
  ViewSubject="";
  ViewClass="";
  constructor(private http: HttpClient) {}

  GradesLoaded = false;

  subjectGrades: SubjectGrades[] = [];
  subjects: SchoolSubject[] = [];
  students: Student[] = [];
  classes: Class[]=[];
  classGrades: ClassOfStudents[]=[];

  ngOnInit(): void {
    this.GetAllSubjectGrades().subscribe({
      next: (data) => {
        this.subjectGrades = data;
      }
    })
    
    this.GetStudents().subscribe({
      next: (data) => {
        this.students = data;
      },
      error: (err) => {
        console.log("dszd");
      }
    });
    this.GetSubjects().subscribe({
      next: (data)=>{
        this.subjects=data
      },error:(err)=>
        alert("nie działa")
    })
    this.ShowClasses().subscribe({
      next:(data)=>{
        this.classes=data;
      },error:(err)=>{
        alert("nie działa");
      }
    })
  }

  GetAllSubjectGrades()  : Observable<SubjectGrades[]> {
    const url = "https://localhost:7211/api/Grades/allSubjectGrades";
    return this.http.get<SubjectGrades[]>(url);
  }

  GetSubjects() : Observable<SchoolSubject[]>  {
    return this.http.get<SchoolSubject[]>(this.subjectsUrl);
  }

  AddGrade(){
     let AddGradeUrl ="https://localhost:7211/api/Grades/AddGrade";
     const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
     let id=this.Subject;
     let sid = this.Student;
     if(sid!=null){
      let studentid = parseInt(sid);
      if(this.Grade!=""&&this.Weight!=""&&this.Subject!=""){
          return this.http.post(AddGradeUrl,{ Mark: this.Grade,Weight: this.Weight,Description:this.Description,SubjectId:id, StudentId:studentid },{headers})
      }
     }
    
    return of([]);
  }

  SubmitAddGrade(){
    this.AddGrade().subscribe({
            next: (data) => {
              console.log("działa")
              window.location.reload()
            },
            error: (err) => {
              console.log("dszd");
            }
          }
    )
    
  }

  GetStudents() : Observable<Student[]> {
    let url ="https://localhost:7211/api/Students/students";
    return this.http.get<Student[]>(url);
  }

  CanAddGrades() : boolean {
    return isTeacher();
  }
  
  ShowClasses() : Observable<Class[]>{
    let url="https://localhost:7211/api/Class/GetClasses";
    return this.http.get<Class[]>(url);
  }

  UpdateClassGrades() {
    let url=`https://localhost:7211/api/Grades/GetGradesForClass/${this.ViewSubject}/${this.ViewClass}`;
    this.http.get<ClassOfStudents[]>(url).subscribe({
      next: (data) => {
        this.classGrades = data;
        this.GradesLoaded= true;
      },
      error: (err) => {
        alert("dszd");
        this.GradesLoaded = false;
      }
    })
  }
}
