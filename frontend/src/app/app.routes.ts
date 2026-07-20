import { Routes } from '@angular/router';
import { ClientManagementComponent } from './components/client-management/client-management';
import { ProductManagementComponent } from './components/product-management/product-management';
import { OrderManagementComponent } from './components/order-management/order-management';
import { TaxManagementComponent } from './components/tax-management/tax-management';


export const routes: Routes = [
  { path: '', redirectTo: 'clients', pathMatch: 'full' },
  { path: 'clients', component: ClientManagementComponent },
  { path: 'produits', component: ProductManagementComponent },
  { path: 'commandes', component: OrderManagementComponent },
    { path: 'taxes', component: TaxManagementComponent }
    

];