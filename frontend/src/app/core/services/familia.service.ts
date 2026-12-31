import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CriarFamiliaRequest,
  EntrarFamiliaRequest,
  FamiliaResponse,
} from '../models/familia.models';

@Injectable({
  providedIn: 'root',
})
export class FamiliaService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/familias`;

  obterMinhaFamilia(): Observable<FamiliaResponse> {
    return this.http.get<FamiliaResponse>(`${this.baseUrl}/minha`);
  }

  criarFamilia(payload: CriarFamiliaRequest): Observable<FamiliaResponse> {
    return this.http.post<FamiliaResponse>(this.baseUrl, payload);
  }

  entrarFamilia(payload: EntrarFamiliaRequest): Observable<FamiliaResponse> {
    return this.http.post<FamiliaResponse>(`${this.baseUrl}/entrar`, payload);
  }
}
