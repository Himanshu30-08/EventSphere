import { Component,OnInit } from '@angular/core';
import { NgFor,NgIf,DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/auth.service';
import { ApiService } from '../../core/api.service';

@Component({standalone:true,imports:[FormsModule,NgFor,NgIf,DatePipe],template:`
<section class="section page-section"><p class="eyebrow">YOUR ACCOUNT</p><h1>Account settings</h1>
<div class="panel"><h2>Profile</h2><label class="account-label">Full name<input name="fullName" [(ngModel)]="fullName" maxlength="100" required></label><p class="muted">Email: {{auth.user()?.email}} · Role: {{auth.user()?.role}}</p><button class="btn btn-primary" (click)="saveProfile()">Save profile</button><p *ngIf="profileMessage" class="muted">{{profileMessage}}</p></div>
<div class="panel"><h2>Change password</h2><div class="account-grid"><label class="account-label">Current password<input type="password" name="currentPassword" [(ngModel)]="currentPassword"></label><label class="account-label">New password (at least 8 characters)<input type="password" name="newPassword" [(ngModel)]="newPassword" minlength="8"></label></div><button class="btn btn-primary" (click)="changePassword()">Update password</button><p *ngIf="passwordMessage" class="muted">{{passwordMessage}}</p></div>
<div class="panel"><h2>Notifications</h2><article class="notification" *ngFor="let n of notifications"><div><b>{{n.type}}</b><p>{{n.message}}</p><small>{{n.createdAt|date:'medium'}}</small></div><button *ngIf="!n.isRead" class="btn btn-outline" (click)="read(n.id)">Mark read</button></article><p *ngIf="!notifications.length" class="muted">No notifications yet.</p></div>
</section>`,styles:[`.account-label{display:flex;flex-direction:column;gap:7px;max-width:460px;margin:12px 0;font-size:.85rem;font-weight:600}.account-label input{padding:12px;border:1px solid #dce4dd;border-radius:8px;font:inherit}.account-grid{display:grid;grid-template-columns:1fr 1fr;gap:18px}.notification{display:flex;justify-content:space-between;gap:14px;align-items:center;padding:12px 0;border-top:1px solid #e4e9e2}.notification p{margin:4px 0}.notification small{color:#71807a}@media(max-width:600px){.account-grid{grid-template-columns:1fr}}`]})
export class AccountComponent implements OnInit {
 fullName=''; currentPassword=''; newPassword=''; profileMessage=''; passwordMessage=''; notifications:any[]=[];
 constructor(public auth:AuthService,private api:ApiService){}
 ngOnInit(){this.fullName=this.auth.user()?.fullName??'';this.loadNotifications();}
 saveProfile(){this.api.updateProfile(this.fullName).subscribe({next:u=>{this.auth.updateUser(u);this.profileMessage='Profile updated.';},error:e=>this.profileMessage=e.error?.message||'Could not update profile.'});}
 changePassword(){if(this.newPassword.length<8){this.passwordMessage='New password must contain at least 8 characters.';return;}this.api.changePassword(this.currentPassword,this.newPassword).subscribe({next:(r:any)=>{this.passwordMessage=r.message;this.currentPassword='';this.newPassword='';},error:e=>this.passwordMessage=e.error?.message||'Could not update password.'});}
 loadNotifications(){this.api.notifications().subscribe(x=>this.notifications=x);}
 read(id:number){this.api.markNotificationRead(id).subscribe(()=>this.loadNotifications());}
}
