import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { HomepageComponent } from './homepage/homepage.component';
import { GradesComponent } from './grades/grades.component';
import { ViewGradeComponent } from './view-grade/view-grade.component';
import { CalendarComponent } from './calendar/calendar.component';
import { MessagesComponent } from './messages/messages.component';
import { ViewMessageComponent } from './view-message/view-message.component';
import { ScheduleComponent } from './schedule/schedule.component';
import { AuthGuard } from './guards/auth.guard';
import { AttendanceComponent } from './attendance/attendance.component';
import { ViewAttendanceComponent } from './view-attendance/view-attendance.component';

const routes: Routes = [
  { path: "", component: LoginComponent},
  { path: "homepage", component: HomepageComponent, canActivate: [AuthGuard] },
  { path: "oceny", component: GradesComponent, canActivate: [AuthGuard] },
  { path: "viewGrade/:id", component: ViewGradeComponent, canActivate: [AuthGuard] },
  { path: "terminarz", component: CalendarComponent, canActivate: [AuthGuard] },
  { path: "wiadomosci", component: MessagesComponent, canActivate: [AuthGuard] },
  { path: "ViewMessage/:id",component:ViewMessageComponent, canActivate: [AuthGuard]},
  { path: "planLekcji",component:ScheduleComponent, canActivate: [AuthGuard]},
  { path: "obecnosci",component:AttendanceComponent, canActivate: [AuthGuard]},
  { path: "viewAttendance/:id",component:ViewAttendanceComponent, canActivate: [AuthGuard]},
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
