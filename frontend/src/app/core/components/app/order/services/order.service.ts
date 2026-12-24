import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'environments/environment';
import { Observable } from 'rxjs';
import { Order } from '../models/order';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  constructor(private httpClient: HttpClient) { }

  getOrderList(): Observable<Order[]> {
    return this.httpClient.get<Order[]>(environment.getApiUrl + '/orders');
  }

  getOrderById(id: number): Observable<Order> {
    return this.httpClient.get<Order>(environment.getApiUrl + `/orders/${id}`);
  }

  addOrder(order: Order): Observable<any> {
    return this.httpClient.post(environment.getApiUrl + '/orders', order, { responseType: 'text' });
  }

  updateOrder(order: Order): Observable<any> {
    return this.httpClient.put(environment.getApiUrl + `/orders/${order.id}`, order, { responseType: 'text' });
  }

  deleteOrder(id: number): Observable<any> {
    return this.httpClient.delete(environment.getApiUrl + `/orders/${id}`, { responseType: 'text' });
  }

}