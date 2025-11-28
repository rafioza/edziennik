import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable, of, Subject } from 'rxjs';
import { Grade, SchoolSubject } from '../grades/grades.component';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-view-grade',
  standalone: false,
  templateUrl: './view-grade.component.html',
  styleUrl: './view-grade.component.css'
})
export class ViewGradeComponent implements OnInit {
  private gradesUrl = 'https://localhost:7211/api/Grades/grades';
  private subjectUrl = 'https://localhost:7211/api/Subjects/subject';
  constructor(private route: ActivatedRoute, private http: HttpClient) { }

  grade: Grade = {} as Grade;
  gradeSubject: SchoolSubject = {} as SchoolSubject;

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      let id = parseInt(params["id"]);
      this.GetGrades().subscribe({
        next: (data) => {
          for (let i=0; i<data.length; i++) {
            if (data[i].id == id) {
              this.grade = data[i];
              console.log(data[i]);
              
              this.GetSubject(data[i].subjectId).subscribe(subData => {
                
                this.gradeSubject = subData;
              })
              break;
            }
          }
          
          
        }
      })
    })
    
  }

  GetGrades() : Observable<Grade[]>  {
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    return this.http.post<Grade[]>(this.gradesUrl, {}, {headers});
    
  }

  GetSubject(id: number) : Observable<SchoolSubject>  {
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    return this.http.post<SchoolSubject>(this.subjectUrl, {id: id}, {headers});
  }
}
