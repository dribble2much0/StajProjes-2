import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'environments/environment';
import { Observable } from 'rxjs';
import { DefectDefinition } from '../models/defect-definition';

@Injectable({
  providedIn: 'root'
})
export class DefectDefinitionService {

  constructor(private httpClient: HttpClient) { }

  getDefectDefinitionList(): Observable<DefectDefinition[]> {
    return this.httpClient.get<DefectDefinition[]>(environment.getApiUrl + '/defect-definitions');
  }

  getDefectDefinitionListBySection(section: string): Observable<DefectDefinition[]> {
    return this.httpClient.get<DefectDefinition[]>(environment.getApiUrl + `/defect-definitions/sections/${section}`);
  }

  getDefectDefinitionById(id: number): Observable<DefectDefinition> {
    return this.httpClient.get<DefectDefinition>(environment.getApiUrl + `/defect-definitions/${id}`);
  }

  addDefectDefinition(defectDefinition: DefectDefinition): Observable<any> {
    return this.httpClient.post(environment.getApiUrl + '/defect-definitions', defectDefinition, { responseType: 'text' });
  }

  updateDefectDefinition(defectDefinition: DefectDefinition): Observable<any> {
    return this.httpClient.put(environment.getApiUrl + `/defect-definitions/${defectDefinition.id}`, defectDefinition, { responseType: 'text' });
  }

  deleteDefectDefinition(id: number): Observable<any> {
    return this.httpClient.delete(environment.getApiUrl + `/defect-definitions/${id}`, { responseType: 'text' });
  }

}