import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { AlertifyService } from 'app/core/services/alertify.service';
import { AuthService } from '../../admin/login/services/auth.service';
import { Order } from './models/order';
import { OrderService } from './services/order.service';

declare var jQuery: any;

@Component({
  selector: 'app-order',
  templateUrl: './order.component.html',
  styleUrls: ['./order.component.scss']
})
export class OrderComponent implements AfterViewInit, OnInit {

  dataSource: MatTableDataSource<Order>;
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns: string[] = ['id', 'orderNumber', 'modelName', 'fabricType', 'update', 'delete'];

  orderForm: FormGroup;

  constructor(
    private orderService: OrderService,
    private alertifyService: AlertifyService,
    private formBuilder: FormBuilder,
    private authService: AuthService) { }

  ngAfterViewInit(): void {
    this.getOrderList();
  }

  ngOnInit() {
    this.createOrderForm();
  }

  createOrderForm() {
    this.orderForm = this.formBuilder.group({
      id: [0],
      orderNumber: ['', [Validators.required, Validators.pattern('.*\\S.*')]],
      modelName: ['', [Validators.required, Validators.pattern('.*\\S.*')]],
      fabricType: ['', [Validators.required, Validators.pattern('.*\\S.*')]]
    });
  }

  clearForm() {
    this.orderForm.reset({ id: 0, orderNumber: '', modelName: '', fabricType: '' });
    this.orderForm.get('orderNumber').enable();
  }

  getOrderList() {
    this.orderService.getOrderList().subscribe(data => {
      this.dataSource = new MatTableDataSource(data);
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
    });
  }

  getOrderById(id: number) {
    this.clearForm();
    this.orderService.getOrderById(id).subscribe(data => {
      this.orderForm.patchValue(data);
      // order number can not be changed
      this.orderForm.get('orderNumber').disable();
    });
  }

  save() {
    if (this.orderForm.invalid) {
      this.orderForm.markAllAsTouched();
      return;
    }

    const order: Order = this.orderForm.getRawValue();

    if (order.id == 0)
      this.addOrder(order);
    else
      this.updateOrder(order);
  }

  addOrder(order: Order) {
    this.orderService.addOrder(order).subscribe(data => this.afterSave(data));
  }

  updateOrder(order: Order) {
    this.orderService.updateOrder(order).subscribe(data => this.afterSave(data));
  }

  afterSave(message: string) {
    this.getOrderList();
    jQuery('#order').modal('hide');
    this.alertifyService.success(message);
    this.clearForm();
  }

  deleteOrder(id: number) {
    this.orderService.deleteOrder(id).subscribe(data => {
      this.alertifyService.success(data);
      this.getOrderList();
    });
  }

  checkClaim(claim: string): boolean {
    return this.authService.claimGuard(claim);
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

}