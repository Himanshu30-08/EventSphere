export interface User { id:number; fullName:string; email:string; role:string; }
export interface AuthResponse { token:string; expiresAt:string; user:User; }
export interface EventItem { id:number; title:string; description:string; category:string; venue:string; startAt:string; endAt:string; capacity:number; confirmedCount:number; waitlistCount:number; status:string; }
export interface Booking { id:number; eventId:number; eventTitle:string; eventStartAt:string; status:string; bookedAt:string; }
export const API_URL='https://eventsphere-api-hp2026-8472-a2cnc9hegsg8cddr.centralindia-01.azurewebsites.net/api';
