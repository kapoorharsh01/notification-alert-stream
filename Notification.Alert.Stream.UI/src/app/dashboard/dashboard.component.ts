import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent {
  notification = '';
  private router = inject(Router);
  private eventSource?: EventSource;

  ngOnInit() {
    const token = localStorage.getItem('auth_token');

    this.eventSource = new EventSource(
      `https://localhost:7058/api/Notification/event?token=${token}`
    );

    // this.eventSource.onmessage = (event) => {
    //   this.notification = event.data;
    // };

     this.eventSource.addEventListener('message', (event) => {
      this.notification = event.data;
    });

    this.eventSource.addEventListener('broadcast', (event) => {
      this.notification = event.data;
    });

    // eventSource.onerror = () => {
    //   eventSource?.close();
    // }
  }

  logout() {
    this.eventSource?.close();
    localStorage.removeItem('auth_token');
    this.router.navigate(['']);
  }

  ngOnDestroy() {
    this.eventSource?.close();
  }
}
//explore notifications type in deep: preview mode n normal mode

// notifi types: push(when app is close) n bell (live app) - what to send when?

// listing of all the older notifications (separate API at the backend)

// how to detect the user's online activity from frontend ():
/*
 
 * unbound (like ngOnDestroy, etc) component's lifecycles hooks
 * set time out inside component for logout (for less server load)
 * autologout option to extend session or logout button
 * deep dive what we can pass in notifications - image, url, undestructive notification, video, custom sound based notifi, 
  


  integrate with backend: paytm or razorpay as of now, later on try to work on stripe
 
 */
