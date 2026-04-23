import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryService } from '../../core/services/inventory.service';
import { InventoryAdjustRequest, InventoryDailyUsageItem } from '../../core/models/inventory.models';

@Component({
  selector: 'app-inventory-endofday-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="layout">
      <h1>Inventory End-of-Day</h1>
      <p class="hint">Review expected usage and adjust on-hand quantities.</p>

      <form class="create-form" (ngSubmit)="createStockItem()">
        <input type="text" name="ingredientName" [(ngModel)]="ingredientName" placeholder="Ingredient" required />
        <input type="number" step="0.01" min="0" name="onHandQty" [(ngModel)]="onHandQty" placeholder="On hand" required />
        <input type="number" step="0.01" min="0" name="reorderLevel" [(ngModel)]="reorderLevel" placeholder="Reorder" required />
        <input type="text" name="unit" [(ngModel)]="unit" placeholder="Unit" required />
        <button type="submit">Add Stock</button>
      </form>

      <div class="actions">
        <button type="button" (click)="applyAdjustments()" [disabled]="!items().length">Apply Adjustments</button>
      </div>

      <div class="table-wrap" *ngIf="items().length; else emptyState">
        <table>
          <thead>
            <tr>
              <th>Ingredient</th>
              <th>Expected usage</th>
              <th>Current on hand</th>
              <th>Reorder</th>
              <th>New on hand</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let item of items()" [class.low]="item.isLowStock">
              <td>{{ item.ingredientName }} ({{ item.unit }})</td>
              <td>{{ item.expectedUsage }}</td>
              <td>{{ item.currentOnHand }}</td>
              <td>{{ item.reorderLevel }}</td>
              <td>
                <input
                  type="number"
                  step="0.01"
                  min="0"
                  [ngModel]="editedOnHand[item.stockItemId]"
                  (ngModelChange)="editedOnHand[item.stockItemId] = $event"
                />
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <ng-template #emptyState>
        <p>No stock items configured yet.</p>
      </ng-template>
    </section>
  `,
  styles: [
    `
      .layout {
        max-width: 1080px;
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
        display: grid;
        grid-template-columns: repeat(5, minmax(120px, 1fr));
        gap: 0.6rem;
        margin: 1rem 0;
      }
      .create-form input {
        padding: 0.55rem;
      }
      .actions {
        margin-bottom: 0.8rem;
      }
      .table-wrap {
        overflow: auto;
      }
      table {
        width: 100%;
        border-collapse: collapse;
      }
      th,
      td {
        padding: 0.55rem;
        border-bottom: 1px solid #e2e8f0;
        text-align: left;
      }
      tr.low {
        background: #fff7ed;
      }
    `
  ]
})
export class InventoryEndofdayPage implements OnInit {
  protected readonly items = signal<InventoryDailyUsageItem[]>([]);
  protected readonly editedOnHand: Record<string, number> = {};

  protected ingredientName = '';
  protected onHandQty = 0;
  protected reorderLevel = 0;
  protected unit = '';

  private readonly restaurantId = '00000000-0000-0000-0000-000000000001';

  constructor(private readonly inventoryService: InventoryService) {}

  ngOnInit(): void {
    this.load();
  }

  protected createStockItem(): void {
    const ingredientName = this.ingredientName.trim();
    const unit = this.unit.trim();
    if (!ingredientName || !unit || this.onHandQty < 0 || this.reorderLevel < 0) {
      return;
    }

    this.inventoryService
      .createStockItem(this.restaurantId, {
        ingredientName,
        onHandQty: this.onHandQty,
        reorderLevel: this.reorderLevel,
        unit
      })
      .subscribe({
        next: () => {
          this.ingredientName = '';
          this.onHandQty = 0;
          this.reorderLevel = 0;
          this.unit = '';
          this.load();
        }
      });
  }

  protected applyAdjustments(): void {
    const adjustments: InventoryAdjustRequest[] = this.items().map((item) => ({
      stockItemId: item.stockItemId,
      newOnHandQty: this.editedOnHand[item.stockItemId] ?? item.currentOnHand
    }));

    this.inventoryService.adjust(this.restaurantId, adjustments).subscribe({
      next: () => this.load()
    });
  }

  private load(): void {
    this.inventoryService.getDailyUsage(this.restaurantId).subscribe({
      next: (items) => {
        this.items.set(items);
        for (const item of items) {
          this.editedOnHand[item.stockItemId] = item.currentOnHand;
        }
      }
    });
  }
}
