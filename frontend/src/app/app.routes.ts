import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { LoginPage } from './features/auth/login.page';
import { DashboardPage } from './features/dashboard/dashboard.page';
import { KitchenQueuePage } from './features/kitchen/kitchen-queue.page';
import { MenuAvailabilityPage } from './features/menu/menu-availability.page';
import { InventoryEndofdayPage } from './features/inventory/inventory-endofday.page';
import { UnauthorizedPage } from './features/unauthorized/unauthorized.page';
import { ReportingPage } from './features/reporting/reporting.page';

export const routes: Routes = [
	{
		path: 'login',
		component: LoginPage
	},
	{
		path: 'dashboard',
		component: DashboardPage,
		canActivate: [authGuard]
	},
	{
		path: 'admin/users',
		component: DashboardPage,
		canActivate: [authGuard, roleGuard],
		data: {
			roles: ['Admin']
		}
	},
	{
		path: 'kitchen/queue',
		component: KitchenQueuePage,
		canActivate: [authGuard, roleGuard],
		data: {
			roles: ['Kitchen', 'SuperAdmin']
		}
	},
	{
		path: 'menu/availability',
		component: MenuAvailabilityPage,
		canActivate: [authGuard, roleGuard],
		data: {
			roles: ['Kitchen', 'SuperAdmin']
		}
	},
	{
		path: 'inventory/endofday',
		component: InventoryEndofdayPage,
		canActivate: [authGuard, roleGuard],
		data: {
			roles: ['Kitchen', 'SuperAdmin']
		}
	},
	{
		path: 'reporting/daily',
		component: ReportingPage,
		canActivate: [authGuard, roleGuard],
		data: {
			roles: ['Admin', 'SuperAdmin']
		}
	},
	{
		path: 'unauthorized',
		component: UnauthorizedPage
	},
	{
		path: '',
		pathMatch: 'full',
		redirectTo: 'dashboard'
	},
	{
		path: '**',
		redirectTo: 'dashboard'
	}
];
