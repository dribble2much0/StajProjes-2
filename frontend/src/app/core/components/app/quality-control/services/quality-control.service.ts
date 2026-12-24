import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { LookUp } from 'app/core/models/LookUp';
import { environment } from 'environments/environment';
import { Observable } from 'rxjs';
import { FinishQualityControl } from '../models/finish-quality-control';
import { QualityControl } from '../models/quality-control';

@Injectable({
  providedIn: 'root'
})
export class QualityControlService {

  constructor(private httpClient: HttpClient) { }

  getMachinists(): Observable<LookUp[]> {
    return this.httpClient.get<LookUp[]>(environment.getApiUrl + '/quality-controls/machinists');
  }

  getSectionManagers(): Observable<LookUp[]> {
    return this.httpClient.get<LookUp[]>(environment.getApiUrl + '/quality-controls/section-managers');
  }

  addQualityControl(qualityControl: QualityControl): Observable<QualityControl> {
    return this.httpClient.post<QualityControl>(environment.getApiUrl + '/quality-controls', qualityControl);
  }

  addDefect(id: number, defectDefinitionId: number): Observable<any> {
    return this.httpClient.post(environment.getApiUrl + `/quality-controls/${id}/defects/${defectDefinitionId}`, {}, { responseType: 'text' });
  }

  deleteDefect(id: number, defectDefinitionId: number): Observable<any> {
    return this.httpClient.delete(environment.getApiUrl + `/quality-controls/${id}/defects/${defectDefinitionId}`, { responseType: 'text' });
  }

  finishQualityControl(id: number, finishQualityControl: FinishQualityControl): Observable<any> {
    return this.httpClient.put(environment.getApiUrl + `/quality-controls/${id}/finish`, finishQualityControl, { responseType: 'text' });
  }

}