import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-unauthorized-page',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="wrap">
      <h1>Access denied</h1>
      <p>Your role does not have permission for this page.</p>
      <a routerLink="/dashboard">Go to dashboard</a>
    </section>
  `,
  styles: [
    `
      .wrap {
        max-width: 620px;
        margin: 4rem auto;
        text-align: center;
      }
      a {
        color: #0f766e;
        font-weight: 700;
      }
    `
  ]
})
export class UnauthorizedPage {}
