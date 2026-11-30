
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIf } from '@angular/common';
import { ApiService } from '../../core/api.service';
import { EventItem } from '../../core/models';

@Component({
  standalone: true,
  imports: [FormsModule, NgIf],
  template: `
    <section class="form-page">
      <p class="eyebrow">EVENT WORKSPACE</p>

      <h1>{{ id ? 'Update event' : 'Create an event' }}</h1>

      <p class="muted">
        Give your community something worth looking forward to.
      </p>

      <form class="editor-card" (ngSubmit)="save()">
        <div class="form-grid">

          <label class="wide">
            Event title
            <input
              name="title"
              [(ngModel)]="form.title"
              required
              maxlength="150"
            >
          </label>

          <label>
            Category
            <select name="category" [(ngModel)]="form.category">
              <option>Technology</option>
              <option>Workshop</option>
              <option>Conference</option>
              <option>Networking</option>
              <option>Cultural</option>
              <option>Webinar</option>
              <option>Other</option>
            </select>
          </label>

          <label>
            Venue
            <input
              name="venue"
              [(ngModel)]="form.venue"
              required
            >
          </label>

          <label>
            Start date & time
            <input
              type="datetime-local"
              name="start"
              [(ngModel)]="form.startAt"
              required
            >
          </label>

          <label>
            End date & time
            <input
              type="datetime-local"
              name="end"
              [(ngModel)]="form.endAt"
              required
            >
          </label>

          <label>
            Seat capacity
            <input
              type="number"
              name="capacity"
              min="1"
              [(ngModel)]="form.capacity"
              required
            >
          </label>

          <label class="wide">
            Description
            <textarea
              name="description"
              rows="5"
              [(ngModel)]="form.description"
              required
            ></textarea>
          </label>

        </div>

        <p class="error" *ngIf="error">{{ error }}</p>

        <div class="form-actions">

          <button
            type="button"
            class="btn btn-outline"
            (click)="router.navigate(['/events'])"
          >
            Cancel
          </button>

          <button class="btn btn-primary">
            {{ id ? 'Save changes' : 'Create draft' }}
          </button>

          <button
            *ngIf="id"
            type="button"
            class="btn btn-outline"
            (click)="publish()"
          >
            Publish
          </button>

        </div>
      </form>
    </section>
  `
})
export class EventFormComponent implements OnInit {

  id: number | null = null;
  error = '';

  form: any = {
    title: '',
    description: '',
    category: 'Technology',
    venue: '',
    startAt: '',
    endAt: '',
    capacity: 50
  };

  constructor(
    private api: ApiService,
    private route: ActivatedRoute,
    public router: Router
  ) {}

  ngOnInit() {
    const n = this.route.snapshot.paramMap.get('id');

    if (n) {
      this.id = +n;

      this.api.event(this.id).subscribe({
        next: e => {
          this.form = {
            ...e,
            startAt: this.local(e.startAt),
            endAt: this.local(e.endAt)
          };
        },
        error: e => {
          this.error =
            e.error?.message || 'Unable to load event details';
        }
      });
    }
  }

  // Convert timezone-less UTC timestamps from the API into local time.
  local(v: string): string {
    if (!v) return '';

    const normalized =
      /(?:Z|[+-]\d{2}:\d{2})$/i.test(v)
        ? v
        : `${v}Z`;

    const d = new Date(normalized);

    if (isNaN(d.getTime())) return '';

    return new Date(
      d.getTime() - d.getTimezoneOffset() * 60000
    )
      .toISOString()
      .slice(0, 16);
  }

  // Convert local form values into UTC before sending them to the API.
  payload() {
    return {
      ...this.form,
      startAt: new Date(this.form.startAt).toISOString(),
      endAt: new Date(this.form.endAt).toISOString()
    };
  }

  save() {
    const req = this.id
      ? this.api.updateEvent(this.id, this.payload())
      : this.api.createEvent(this.payload());

    req.subscribe({
      next: () => {
        this.router.navigate(['/events']);
      },
      error: e => {
        this.error =
          e.error?.message || 'Unable to save event';
      }
    });
  }

  publish() {
    if (this.id) {
      this.api.publish(this.id).subscribe({
        next: () => {
          this.router.navigate(['/events']);
        },
        error: e => {
          this.error =
            e.error?.message || 'Publish failed';
        }
      });
    }
  }
}
