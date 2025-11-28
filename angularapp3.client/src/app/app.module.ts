import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from './login/login.component';
import { FormsModule } from '@angular/forms';
import { HomepageComponent } from './homepage/homepage.component';
import { NavComponent } from './nav/nav.component';
import { GradesComponent } from './grades/grades.component';
import { ViewGradeComponent } from './view-grade/view-grade.component';
import { CalendarComponent } from './calendar/calendar.component';
import { MessagesComponent } from './messages/messages.component';
import { ViewMessageComponent } from './view-message/view-message.component';
import { ScheduleComponent } from './schedule/schedule.component';
import { JwtModule } from "@auth0/angular-jwt";
import { AuthGuard } from './guards/auth.guard';
import { DividerModule } from 'primeng/divider';
import { PasswordModule } from 'primeng/password';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { NgClass } from '@angular/common';
import { AttendanceComponent } from './attendance/attendance.component';
import { ViewAttendanceComponent } from './view-attendance/view-attendance.component';

export function tokenGetter() { 
  return localStorage.getItem("jwt"); 
}

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    HomepageComponent,
    NavComponent,
    GradesComponent,
    ViewGradeComponent,
    CalendarComponent,
    MessagesComponent,
    ViewMessageComponent,
    ScheduleComponent,
    AttendanceComponent,
    ViewAttendanceComponent,
  ],
  imports: [
    BrowserModule, HttpClientModule,
     BrowserAnimationsModule,
    AppRoutingModule,
    FormsModule,
    ButtonModule,       // ← dodaj
    InputTextModule,
    PasswordModule,
    DividerModule,
    NgClass,
    JwtModule.forRoot({
      config: {
        tokenGetter: tokenGetter,
        allowedDomains: ["localhost:7211"],
        disallowedRoutes: []
      }
    })
  ],
  providers: [AuthGuard,],
  bootstrap: [AppComponent]
  

})
export class AppModule { }
