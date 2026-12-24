import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'environments/environment';
import { Observable } from 'rxjs';
import { Machine } from '../models/machine';

@Injectable({
  providedIn: 'root'
})
export class MachineService {

  constructor(private httpClient: HttpClient) { }

  getMachineList(): Observable<Machine[]> {
    return this.httpClient.get<Machine[]>(environment.getApiUrl + '/machines');
  }

  getMachineById(id: number): Observable<Machine> {
    return this.httpClient.get<Machine>(environment.getApiUrl + `/machines/${id}`);
  }

  addMachine(machine: Machine): Observable<any> {
    return this.httpClient.post(environment.getApiUrl + '/machines', machine, { responseType: 'text' });
  }

  updateMachine(machine: Machine): Observable<any> {
    return this.httpClient.put(environment.getApiUrl + `/machines/${machine.id}`, machine, { responseType: 'text' });
  }

  deleteMachine(id: number): Observable<any> {
    return this.httpClient.delete(environment.getApiUrl + `/machines/${id}`, { responseType: 'text' });
  }

}