import { Component,OnInit } from '@angular/core';
import { NgFor,NgIf } from '@angular/common';
import { ActivatedRoute,RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';

@Component({standalone:true,imports:[NgFor,NgIf,RouterLink],template:`
<section class="section page-section"><p class="eyebrow">EVENT OPERATIONS</p><h1>Attendance</h1><p class="muted">Mark confirmed participants who attended this event. Attendance can be recorded after the event ends.</p>
<div class="panel"><p *ngIf="message" class="muted">{{message}}</p><div class="table-row table-head"><b>Participant</b><b>Email</b><b>Booking</b><b>Attendance</b></div><div class="table-row" *ngFor="let b of bookings"><span>{{b.participant}}</span><span>{{b.email}}</span><span>{{b.status}}</span><span><button *ngIf="b.status==='Confirmed'" class="btn" [class.btn-primary]="!b.attended" [class.btn-outline]="b.attended" (click)="mark(b.id,!b.attended)">{{b.attended?'Present ✓':'Mark present'}}</button><small *ngIf="b.status!=='Confirmed'">—</small></span></div><p *ngIf="!bookings.length" class="empty">No bookings found for this event.</p></div><a routerLink="/events" class="btn btn-outline">Back to events</a></section>
`})
export class AttendanceComponent implements OnInit {
 bookings:any[]=[]; message=''; id=0;
 constructor(private route:ActivatedRoute,private api:ApiService){}
 ngOnInit(){this.id=Number(this.route.snapshot.paramMap.get('id'));this.load();}
 load(){this.api.eventBookings(this.id).subscribe({next:x=>this.bookings=x,error:e=>this.message=e.error?.message||'Unable to load participant list.'});}
 mark(id:number,attended:boolean){this.api.markAttendance(id,attended).subscribe({next:()=>{this.message='Attendance updated.';this.load();},error:e=>this.message=e.error?.message||'Could not update attendance.'});}
}
