import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MenuService } from '../../core/services/menu.service';
import { MenuItem } from '../../core/models/menu.models';

@Component({
  selector: 'app-menu-availability-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="layout">
      <h1>Menu Availability</h1>
      <p class="hint">Create items and toggle availability for kitchen operations.</p>

      <form class="create-form" (ngSubmit)="createItem()">
        <input type="text" name="name" [(ngModel)]="name" placeholder="Item name" required />
        <input type="number" step="0.01" min="0.01" name="price" [(ngModel)]="price" placeholder="Price" required />
        <button type="submit">Add Item</button>
      </form>

      <div class="grid" *ngIf="items().length; else emptyState">
        <article class="card" *ngFor="let item of items()">
          <h2>{{ item.name }}</h2>
          <p>Price: {{ item.price | currency : 'EUR' }}</p>
          <p>
            Status:
            <strong [class.ok]="item.isAvailable" [class.off]="!item.isAvailable">
              {{ item.isAvailable ? 'Available' : 'Unavailable' }}
            </strong>
          </p>
          <button type="button" (click)="toggle(item)">
            Set {{ item.isAvailable ? 'Unavailable' : 'Available' }}
          </button>
        </article>
      </div>

      <ng-template #emptyState>
        <p>No menu items yet.</p>
      </ng-template>
    </section>
  `,
  styles: [
    `
      .layout {
        max-width: 980px;
        margin: 2rem auto;
        background: #fff;
        border-radius: 12px;
        padding: 1.5rem;
        box-shadow: 0 12px 30px rgba(0, 0, 0, 0.08);
      }
      .hint {
        color: #475569;
      }
      .create-form {
        display: flex;
        gap: 0.75rem;
        margin: 1rem 0 1.25rem;
      }
      .create-form input {
        padding: 0.6rem;
      }
      .grid {
        display: grid;
        gap: 1rem;
        grid-template-columns: repeat(auto-fit, minmax(230px, 1fr));
      }
      .card {
        border: 1px solid #e2e8f0;
        border-radius: 10px;
        padding: 1rem;
      }
      .ok {
        color: #166534;
      }
      .off {
        color: #991b1b;
      }
    `
  ]
})
export class MenuAvailabilityPage implements OnInit {
  protected readonly items = signal<MenuItem[]>([]);
  protected name = '';
  protected price = 10;

  private readonly restaurantId = '00000000-0000-0000-0000-000000000001';

  constructor(private readonly menuService: MenuService) {}

  ngOnInit(): void {
    this.loadItems();
  }

  protected createItem(): void {
    const normalizedName = this.name.trim();
    if (!normalizedName || this.price <= 0) {
      return;
    }

    this.menuService.create(this.restaurantId, { name: normalizedName, price: this.price }).subscribe({
      next: () => {
        this.name = '';
        this.price = 10;
        this.loadItems();
      }
    });
  }

  protected toggle(item: MenuItem): void {
    this.menuService.updateAvailability(item.id, !item.isAvailable).subscribe({
      next: () => this.loadItems()
    });
  }

  private loadItems(): void {
    this.menuService.getAll(this.restaurantId).subscribe({
      next: (items) => this.items.set(items)
    });
  }
}
